using Library.DAL.Models;

namespace Library.BLL.Interfaces;

public interface IGenericRepository<T> where T : BaseEntity
{
    Task<IEnumerable<T>> GetAllAsync();
    Task<T?> GetByIdAsync(params object[] keyValues);
    Task CreateAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
}
