using Library.BLL.Interfaces;
using Library.DAL.Data;
using Library.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace Library.BLL.Implementations;

public class BookRepository : GenericRepository<Book>, IBookRepository
{
    public BookRepository(LibraryDbContext context) : base(context)
    {
    }

    public async Task<bool> AnyByAuthorIdAsync(int authorId)
    {
        return await _dbSet.AnyAsync(book => book.AuthorId == authorId);
    }
}
