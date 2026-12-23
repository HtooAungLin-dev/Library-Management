using System.Linq.Expressions;
using LibraryManagement.Data;
using LibraryManagement.Dtos;
using LibraryManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagement.Services;

public interface ICrudService<TRequest, TResponse>
{
    Task<List<TResponse>> GetAllAsync(PageQuery query, CancellationToken cancellationToken);
    Task<TResponse> GetAsync(int id, CancellationToken cancellationToken);
    Task<(int Id, TResponse Item)> CreateAsync(TRequest request, CancellationToken cancellationToken);
    Task UpdateAsync(int id, TRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(int id, CancellationToken cancellationToken);
}

/// <summary>
/// Create, read, update and delete logic written once and reused.
/// Each child class only says how its own data is searched, checked and copied.
/// </summary>
public abstract class CrudService<TEntity, TRequest, TResponse>(LibraryDbContext db)
    : ICrudService<TRequest, TResponse>
    where TEntity : BaseEntity, new()
{
    protected LibraryDbContext Db { get; } = db;
    protected abstract Expression<Func<TEntity, TResponse>> Projection { get; }
    protected abstract IQueryable<TEntity> Search(IQueryable<TEntity> source, string term);
    protected abstract void Apply(TEntity entity, TRequest request);
    protected virtual Task ValidateAsync(TEntity entity, TRequest request, CancellationToken cancellationToken)
        => Task.CompletedTask;

    public Task<List<TResponse>> GetAllAsync(PageQuery query, CancellationToken cancellationToken)
    {
        IQueryable<TEntity> source = Db.Set<TEntity>().AsNoTracking();
        if (!string.IsNullOrWhiteSpace(query.Search)) source = Search(source, query.Search.Trim());
        return source.OrderBy(item => item.Id)
            .Skip((query.Page - 1) * query.PageSize).Take(query.PageSize)
            .Select(Projection).ToListAsync(cancellationToken);
    }

    public async Task<TResponse> GetAsync(int id, CancellationToken cancellationToken)
        => await Db.Set<TEntity>().Where(item => item.Id == id).Select(Projection).FirstOrDefaultAsync(cancellationToken)
           ?? throw new NotFoundException(typeof(TEntity).Name, id);

    public async Task<(int Id, TResponse Item)> CreateAsync(TRequest request, CancellationToken cancellationToken)
    {
        // 1. check the rules, 2. copy the values, 3. save
        var entity = new TEntity();
        await ValidateAsync(entity, request, cancellationToken);
        Apply(entity, request);
        Db.Add(entity);
        await Db.SaveChangesAsync(cancellationToken);
        return (entity.Id, await GetAsync(entity.Id, cancellationToken));
    }

    public async Task UpdateAsync(int id, TRequest request, CancellationToken cancellationToken)
    {
        var entity = await FindAsync(id, cancellationToken);
        await ValidateAsync(entity, request, cancellationToken);
        Apply(entity, request);
        await Db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken)
    {
        Db.Remove(await FindAsync(id, cancellationToken));
        await Db.SaveChangesAsync(cancellationToken);
    }

    private async Task<TEntity> FindAsync(int id, CancellationToken cancellationToken)
        => await Db.Set<TEntity>().FindAsync([id], cancellationToken)
           ?? throw new NotFoundException(typeof(TEntity).Name, id);

    protected async Task EnsureLibraryExistsAsync(int libraryId, CancellationToken cancellationToken)
    {
        if (!await Db.Libraries.AnyAsync(item => item.Id == libraryId, cancellationToken))
            throw new NotFoundException(nameof(Library), libraryId);
    }
}
