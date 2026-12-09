using MVCGymProject.DAL.Models;
using System.Linq.Expressions;

namespace MVCGymProject.DAL.Repositories.Interfaces;

public interface IGenericRepository<T> where T : BaseEntity
{
    Task<IEnumerable<T>> GetAllAsync(bool trackChanges = false, CancellationToken ct = default,
        params Expression<Func<T, object>>[] includes);

    Task<T?> GetByIdAsync(int id, bool trackChanges = false, CancellationToken ct = default,
        params Expression<Func<T, object>>[] includes);

    Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate, bool trackChanges = false,
        CancellationToken ct = default, params Expression<Func<T, object>>[] includes);

    Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, bool trackChanges = false,
        CancellationToken ct = default, params Expression<Func<T, object>>[] includes);

    Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);

    Task<int> CountAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default);

    Task AddAsync(T entity, CancellationToken ct = default);
    void Update(T entity);
    void Remove(T entity);
}
