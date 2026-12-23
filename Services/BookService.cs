using System.Linq.Expressions;
using LibraryManagement.Data;
using LibraryManagement.Dtos;
using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Services;

/// <summary>Rules for books.</summary>
public class BookService(LibraryDbContext db)
    : CrudService<Book, BookRequest, BookResponse>(db), IBookService
{
    protected override Expression<Func<Book, BookResponse>> Projection =>
        item => new BookResponse(item.Id, item.LibraryId, item.Title, item.Author, item.Isbn, item.TotalCopies, item.AvailableCopies);

    protected override IQueryable<Book> Search(IQueryable<Book> query, string term) =>
        query.Where(item => item.Title.Contains(term) || item.Author.Contains(term) || item.Isbn == term);

    protected override async Task ValidateAsync(Book book, BookRequest request, CancellationToken cancellationToken)
    {
        await EnsureLibraryExistsAsync(request.LibraryId, cancellationToken);
        if (book.Id != 0 && book.LibraryId != request.LibraryId && await Db.Loans.AnyAsync(item => item.BookId == book.Id, cancellationToken))
            throw new BusinessRuleException("A book with loan history cannot move to another library.");
    }

    protected override void Apply(Book book, BookRequest request)
    {
        book.LibraryId = request.LibraryId;
        book.Title = request.Title.Trim();
        book.Author = request.Author.Trim();
        book.Isbn = request.Isbn.Trim();
        book.SetTotalCopies(request.TotalCopies);
    }
}
