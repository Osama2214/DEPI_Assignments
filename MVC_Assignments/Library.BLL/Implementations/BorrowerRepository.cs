using Library.BLL.Interfaces;
using Library.DAL.Data;
using Library.DAL.Models;

namespace Library.BLL.Implementations;

public class BorrowerRepository : GenericRepository<Borrower>, IBorrowerRepository
{
    public BorrowerRepository(LibraryDbContext context) : base(context)
    {
    }
}
