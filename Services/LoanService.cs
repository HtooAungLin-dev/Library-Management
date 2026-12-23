using System.Linq.Expressions;
using LibraryManagement.Data;
using LibraryManagement.Dtos;
using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Services;

public interface ILoanService
{
    Task<List<LoanResponse>> GetAllAsync(bool activeOnly, PageQuery query, CancellationToken cancellationToken);
    Task<LoanResponse> GetAsync(int id, CancellationToken cancellationToken);
    Task<LoanResponse> BorrowAsync(BorrowRequest request, CancellationToken cancellationToken);
    Task<LoanResponse> ReturnAsync(int id, CancellationToken cancellationToken);
}

/// <summary>Borrow and return rules.</summary>
public class LoanService(LibraryDbContext db) : ILoanService
{
    private static readonly Expression<Func<Loan, LoanResponse>> Projection = loan => new LoanResponse(
        loan.Id, loan.BookId, loan.Book!.Title, loan.MemberId, loan.Member!.FullName, loan.CreatedAt, loan.DueAt, loan.ReturnedAt);

    public Task<List<LoanResponse>> GetAllAsync(bool activeOnly, PageQuery query, CancellationToken cancellationToken)
    {
        IQueryable<Loan> source = db.Loans.AsNoTracking();
        if (activeOnly) source = source.Where(loan => loan.ReturnedAt == null);
        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim();
            source = source.Where(loan => loan.Book!.Title.Contains(term) || loan.Member!.FullName.Contains(term));
        }
        return source.OrderByDescending(loan => loan.Id)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize)
            .Select(Projection).ToListAsync(cancellationToken);
    }

    public async Task<LoanResponse> GetAsync(int id, CancellationToken cancellationToken)
        => await db.Loans.Where(loan => loan.Id == id).Select(Projection).FirstOrDefaultAsync(cancellationToken)
           ?? throw new NotFoundException(nameof(Loan), id);

    public async Task<LoanResponse> BorrowAsync(BorrowRequest request, CancellationToken cancellationToken)
    {
        var book = await db.Books.FindAsync([request.BookId], cancellationToken) ?? throw new NotFoundException(nameof(Book), request.BookId);
        var member = await db.Members.FindAsync([request.MemberId], cancellationToken)
                     ?? throw new NotFoundException(nameof(Member), request.MemberId);

        if (!member.IsActive) throw new BusinessRuleException("The member is inactive.");
        if (member.LibraryId != book.LibraryId)
            throw new BusinessRuleException("The member and book belong to different libraries.");
        if (await db.Loans.AnyAsync(loan => loan.BookId == book.Id && loan.MemberId == member.Id && loan.ReturnedAt == null, cancellationToken))
            throw new BusinessRuleException("The member already has this book.");

        // All checks passed: take one copy and record the loan.
        book.CheckOut();
        var loan = new Loan { BookId = book.Id, MemberId = member.Id, DueAt = DateTime.UtcNow.AddDays(request.Days) };
        db.Loans.Add(loan);
        await db.SaveChangesAsync(cancellationToken); // one transaction; RowVersion blocks double-lending the last copy
        return await GetAsync(loan.Id, cancellationToken);
    }

    public async Task<LoanResponse> ReturnAsync(int id, CancellationToken cancellationToken)
    {
        var loan = await db.Loans.Include(loan => loan.Book).FirstOrDefaultAsync(loan => loan.Id == id, cancellationToken)
                   ?? throw new NotFoundException(nameof(Loan), id);
        loan.Return();
        loan.Book!.CheckIn();
        await db.SaveChangesAsync(cancellationToken);
        return await GetAsync(id, cancellationToken);
    }
}
