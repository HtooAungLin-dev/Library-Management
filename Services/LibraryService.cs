using System.Linq.Expressions;
using LibraryManagement.Data;
using LibraryManagement.Dtos;
using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Services;

/// <summary>Rules for libraries.</summary>
public class LibraryService(LibraryDbContext db)
    : CrudService<Library, LibraryRequest, LibraryResponse>(db), ILibraryService
{
    protected override Expression<Func<Library, LibraryResponse>> Projection =>
        item => new LibraryResponse(item.Id, item.Name, item.Address);

    protected override IQueryable<Library> Search(IQueryable<Library> query, string term) =>
        query.Where(item => item.Name.Contains(term));

    protected override void Apply(Library library, LibraryRequest request)
    {
        library.Name = request.Name.Trim();
        library.Address = request.Address.Trim();
    }
}
