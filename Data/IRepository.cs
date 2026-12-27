using StoreApi.Models;

namespace StoreApi.Data;

public interface IRepository<T> where T : class, IEntity
{
    IReadOnlyList<T> GetAll();
    T? GetById(int id);
    T Add(T entity);
    bool Delete(int id);
}
