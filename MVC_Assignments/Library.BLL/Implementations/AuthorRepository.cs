using Library.BLL.Interfaces;
using Library.DAL.Data;
using Library.DAL.Models;

namespace Library.BLL.Implementations;

public class AuthorRepository : GenericRepository<Author>, IAuthorRepository
{
    public AuthorRepository(LibraryDbContext context) : base(context)
    {
    }
}
