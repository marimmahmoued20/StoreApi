using System.Collections.Concurrent;
using StoreApi.Models;

namespace StoreApi.Data;

// Data is lost on restart. Replace with an EF Core repository for a real database.
public class InMemoryRepository<T> : IRepository<T> where T : class, IEntity
{
    private readonly ConcurrentDictionary<int, T> _items = new();
    private int _lastId;

    public IReadOnlyList<T> GetAll() => _items.Values.OrderBy(x => x.Id).ToList();

    public T? GetById(int id) => _items.GetValueOrDefault(id);

    public T Add(T entity)
    {
        entity.Id = Interlocked.Increment(ref _lastId);
        _items[entity.Id] = entity;
        return entity;
    }

    public bool Delete(int id) => _items.TryRemove(id, out _);
}
