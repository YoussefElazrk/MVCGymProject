using System.Linq.Expressions;
using MVCGymProject.DAL.Models;
using MVCGymProject.DAL.Repositories.Interfaces;

namespace MVCGymProject.Tests.Infrastructure;

/// <summary>
/// An in-memory stand-in for the EF repository. It answers the same questions
/// the services ask and keeps the rows in a plain list, so a test can look at
/// them afterwards. Navigation properties are not filled in automatically: a
/// test that needs a Booking.Session sets it itself.
/// </summary>
public class FakeRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    private readonly List<T> _rows;

    public FakeRepository() : this(new List<T>())
    {
    }

    public FakeRepository(List<T> rows)
    {
        _rows = rows;
    }

    public IReadOnlyList<T> Rows => _rows;

    public Task<IEnumerable<T>> GetAllAsync(bool trackChanges = false, CancellationToken ct = default,
        params Expression<Func<T, object>>[] includes) =>
        Task.FromResult<IEnumerable<T>>(_rows.ToList());

    public Task<T?> GetByIdAsync(int id, bool trackChanges = false, CancellationToken ct = default,
        params Expression<Func<T, object>>[] includes) =>
        Task.FromResult(_rows.FirstOrDefault(row => row.Id == id));

    public Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate, bool trackChanges = false,
        CancellationToken ct = default, params Expression<Func<T, object>>[] includes) =>
        Task.FromResult<IEnumerable<T>>(_rows.Where(predicate.Compile()).ToList());

    public Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, bool trackChanges = false,
        CancellationToken ct = default, params Expression<Func<T, object>>[] includes) =>
        Task.FromResult(_rows.FirstOrDefault(predicate.Compile()));

    public Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default) =>
        Task.FromResult(_rows.Any(predicate.Compile()));

    public Task<int> CountAsync(Expression<Func<T, bool>> predicate, CancellationToken ct = default) =>
        Task.FromResult(_rows.Count(predicate.Compile()));

    public Task AddAsync(T entity, CancellationToken ct = default)
    {
        if (entity.Id == 0)
        {
            entity.Id = _rows.Count == 0 ? 1 : _rows.Max(row => row.Id) + 1;
        }

        _rows.Add(entity);
        return Task.CompletedTask;
    }

    public void Update(T entity)
    {
        // The service mutates the object it read, and the list holds that same
        // object, so there is nothing to copy back.
    }

    public void Remove(T entity) => _rows.Remove(entity);
}
