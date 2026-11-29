using Library.DAL.Models;

namespace Library.BLL.Interfaces;

public interface IBookRepository : IGenericRepository<Book>
{
    Task<bool> AnyByAuthorIdAsync(int authorId);
}
