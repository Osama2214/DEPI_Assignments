using Library.BLL.Interfaces;
using Library.DAL.Data;

namespace Library.BLL.Implementations;

public class UnitOfWork : IUnitOfWork
{
    private readonly LibraryDbContext _context;
    private readonly Lazy<IAuthorRepository> _authors;
    private readonly Lazy<IBookRepository> _books;
    private readonly Lazy<IBorrowerRepository> _borrowers;
    private readonly Lazy<ILoanRepository> _loans;

    public UnitOfWork(LibraryDbContext context)
    {
        _context = context;
        _authors = new Lazy<IAuthorRepository>(() => new AuthorRepository(_context));
        _books = new Lazy<IBookRepository>(() => new BookRepository(_context));
        _borrowers = new Lazy<IBorrowerRepository>(() => new BorrowerRepository(_context));
        _loans = new Lazy<ILoanRepository>(() => new LoanRepository(_context));
    }

    public IAuthorRepository Authors => _authors.Value;
    public IBookRepository Books => _books.Value;
    public IBorrowerRepository Borrowers => _borrowers.Value;
    public ILoanRepository Loans => _loans.Value;

    public async Task<int> SaveChangesAsync()
    {
        return await _context.SaveChangesAsync();
    }
}
