using Aplication.DTOs.Book;
using Application.Result;

namespace Aplication.Interfaces;

public interface IBookService
{
    Task<Result<List<BookDto>>> GetAllAsync();
    Task<Result<BookDto>> GetByIdAsync(int id);
    Task<Result<BookDto>> CreateAsync(CreateBookDto dto);
    Task<Result<BookDto>> UpdateAsync(int id, UpdateBookDto dto);
    Task<Result<bool>> DeleteAsync(int id);

}