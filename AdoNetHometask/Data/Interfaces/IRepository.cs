using System.Data.Common;

namespace Data.Interfaces;

public interface IRepository<T>
{
    Task<int> AddAsync(T entity);

    Task<List<T>> GetAllAsync();

    Task<T?> GetByIdAsync(int id);
    
    Task DeleteAsync(T entity);

    Task DeleteByIdAsync(int id);

    Task UpdateAsync(T entity);

    T GetEntityFromReader(DbDataReader reader);
}
