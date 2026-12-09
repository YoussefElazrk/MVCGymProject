using MVCGymProject.DAL.Models;
using MVCGymProject.DAL.Repositories.Interfaces;

namespace MVCGymProject.Tests.Infrastructure;

/// <summary>Hands out one <see cref="FakeRepository{T}"/> per entity type.</summary>
public class FakeUnitOfWork : IUnitOfWork
{
    private readonly Dictionary<Type, object> _repositories = new();

    public int SaveCount { get; private set; }

    public IGenericRepository<T> Repository<T>() where T : BaseEntity
    {
        if (!_repositories.TryGetValue(typeof(T), out var repository))
        {
            repository = new FakeRepository<T>();
            _repositories[typeof(T)] = repository;
        }

        return (IGenericRepository<T>)repository;
    }

    /// <summary>The typed fake, so a test can seed rows and read them back.</summary>
    public FakeRepository<T> Rows<T>() where T : BaseEntity => (FakeRepository<T>)Repository<T>();

    public Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        SaveCount++;
        return Task.FromResult(1);
    }
}
