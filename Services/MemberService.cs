using System.Linq.Expressions;
using LibraryManagement.Data;
using LibraryManagement.Dtos;
using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Services;

/// <summary>Rules for members.</summary>
public class MemberService(LibraryDbContext db)
    : CrudService<Member, MemberRequest, MemberResponse>(db), IMemberService
{
    protected override Expression<Func<Member, MemberResponse>> Projection =>
        item => new MemberResponse(item.Id, item.LibraryId, item.FullName, item.Email, item.IsActive);

    protected override IQueryable<Member> Search(IQueryable<Member> query, string term) =>
        query.Where(item => item.FullName.Contains(term) || item.Email.Contains(term));

    protected override async Task ValidateAsync(Member member, MemberRequest request, CancellationToken cancellationToken)
    {
        await EnsureLibraryExistsAsync(request.LibraryId, cancellationToken);
        if (member.Id != 0 && member.LibraryId != request.LibraryId && await Db.Loans.AnyAsync(item => item.MemberId == member.Id, cancellationToken))
            throw new BusinessRuleException("A member with loan history cannot move to another library.");
    }

    protected override void Apply(Member member, MemberRequest request)
    {
        member.LibraryId = request.LibraryId;
        member.FullName = request.FullName.Trim();
        member.Email = request.Email.Trim();
        member.IsActive = request.IsActive;
    }
}
