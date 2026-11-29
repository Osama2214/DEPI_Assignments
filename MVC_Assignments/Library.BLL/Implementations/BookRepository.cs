using Library.BLL.Interfaces;
using Library.DAL.Data;
using Library.DAL.Models;

namespace Library.BLL.Implementations;

public class BookRepository : GenericRepository<Book>, IBookRepository
{
    public BookRepository(LibraryDbContext context) : base(context)
    {
    }
}
