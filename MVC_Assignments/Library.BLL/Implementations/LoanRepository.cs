using Library.BLL.Interfaces;
using Library.DAL.Data;
using Library.DAL.Models;

namespace Library.BLL.Implementations;

public class LoanRepository : GenericRepository<Loan>, ILoanRepository
{
    public LoanRepository(LibraryDbContext context) : base(context)
    {
    }
}
