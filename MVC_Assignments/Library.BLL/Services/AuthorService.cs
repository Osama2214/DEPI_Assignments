using Library.BLL.Interfaces;
using Library.BLL.Models;
using Library.DAL.Models;

namespace Library.BLL.Services;

public class AuthorService : IAuthorService
{
    private readonly IUnitOfWork _unitOfWork;

    public AuthorService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<PaginatedList<Author>>> GetAllAsync(int pageIndex, int pageSize)
    {
        var authors = await _unitOfWork.Authors.GetAllAsync();
        var paginatedList = PaginatedList<Author>.Create(authors, pageIndex, pageSize);
        return Result<PaginatedList<Author>>.Success(paginatedList);
    }

    public async Task<Result<Author>> GetByIdAsync(int id)
    {
        var author = await _unitOfWork.Authors.GetByIdAsync(id);

        return author is null
            ? Result<Author>.Failure("Author is not found.")
            : Result<Author>.Success(author);
    }

    public async Task<Result<Author>> CreateAsync(Author author)
    {
        await _unitOfWork.Authors.CreateAsync(author);
        await _unitOfWork.SaveChangesAsync();
        return Result<Author>.Success(author);
    }

    public async Task<Result<Author>> UpdateAsync(Author author)
    {
        var result = await GetByIdAsync(author.Id);

        if (!result.Succeeded || result.Data is null)
            return result;

        var existingAuthor = result.Data;
        existingAuthor.Name = author.Name;
        existingAuthor.BirthDate = author.BirthDate;

        _unitOfWork.Authors.Update(existingAuthor);
        await _unitOfWork.SaveChangesAsync();
        return Result<Author>.Success(existingAuthor);
    }

    public async Task<Result<Author>> DeleteAsync(int id)
    {
        var result = await GetByIdAsync(id);

        if (!result.Succeeded || result.Data is null)
            return result;

        if (await _unitOfWork.Books.AnyByAuthorIdAsync(id))
            return Result<Author>.Failure(
                "This author cannot be deleted because they have books.");

        _unitOfWork.Authors.Delete(result.Data);
        await _unitOfWork.SaveChangesAsync();
        return result;
    }
}
