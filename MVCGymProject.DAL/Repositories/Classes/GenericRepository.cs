using Microsoft.EntityFrameworkCore;
using MVCGymProject.DAL.Data;
using MVCGymProject.DAL.Models;
using MVCGymProject.DAL.Repositories.Interfaces;
using System.Linq.Expressions;

namespace MVCGymProject.DAL.Repositories.Classes;

public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    protected readonly GymDbContext _dbContext;

    public GenericRepository(GymDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<IEnumerable<T>> GetAllAsync(bool trackChanges = false, CancellationToken ct = default,
        params Expression<Func<T, object>>[] includes)
    {
        return await WithIncludes(GetQuery(trackChanges), includes).ToListAsync(ct);
    }

    public async Task<T?> GetByIdAsync(int id, bool trackChanges = false, CancellationToken ct = default,
        params Expression<Func<T, object>>[] includes)
    {
        return await WithIncludes(GetQuery(trackChanges), includes)
            .FirstOrDefaultAsync(e => e.Id == id, ct);
    }

    public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate, bool trackChanges = false,
        CancellationToken ct = default, params Expression<Func<T, object>>[] includes)
    {
        return await WithIncludes(GetQuery(trackChanges), includes).Where(predicate).ToListAsync(ct);
    }

    public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, bool trackChanges = false,
        CancellationToken ct = default, params Expression<Func<T, object>>[] includes)
    {
        return await WithIncludes(GetQuery(trackChanges), includes).FirstOrDefaultAsync(predicate, ct);
    }

    public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
    {
        return GetQuery(false).AnyAsync(predicate, ct);
    }

    public Task<int> CountAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default)
    {
        return GetQuery(false).CountAsync(predicate, ct);
    }

    public async Task AddAsync(T entity, CancellationToken ct = default)
    {
        await _dbContext.Set<T>().AddAsync(entity, ct);
    }

    public void Update(T entity)
    {
        _dbContext.Set<T>().Update(entity);
    }

    public void Remove(T entity)
    {
        _dbContext.Set<T>().Remove(entity);
    }

    protected virtual IQueryable<T> GetQuery(bool trackChanges)
    {
        IQueryable<T> query = _dbContext.Set<T>();
        return trackChanges ? query : query.AsNoTracking();
    }

    protected static IQueryable<T> WithIncludes(IQueryable<T> query, params Expression<Func<T, object>>[] includes)
    {
        foreach (var include in includes)
        {
            query = query.Include(include);
        }

        return query;
    }
}
