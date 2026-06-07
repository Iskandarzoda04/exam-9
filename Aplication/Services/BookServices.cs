using Aplication.DTOs.Book;
using Aplication.Interfaces;
using Aplication.Repositories;
using Application.Result;
using Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Aplication.Services;

public class BookServices : IBookService
{
    private readonly IBookRepository _bookRepository;
    private readonly ILogger<BookServices> _logger;

    public BookServices(IBookRepository bookRepository, ILogger<BookServices> logger)
    {
        _bookRepository = bookRepository;
        _logger = logger;
    }

    
    public async Task<Result<BookDto>> CreateAsync(CreateBookDto dto)
    {
        try
        {

            if (string.IsNullOrWhiteSpace(dto.Title))
                return Result<BookDto>.Fail("Title is required", ErrorType.Validation);

            if (dto.Title.Length < 2)
                return Result<BookDto>.Fail("Title is too short", ErrorType.Validation);

            if (dto.Title.Length > 200)
                return Result<BookDto>.Fail("Title is too long (max 200)", ErrorType.Validation);

            if (string.IsNullOrWhiteSpace(dto.Author))
                return Result<BookDto>.Fail("Author is required", ErrorType.Validation);

            if (dto.Price <= 0)
                return Result<BookDto>.Fail("Price must be greater than 0", ErrorType.Validation);

            if (dto.PublishedYear < 1800 || dto.PublishedYear > DateTime.Now.Year)
                return Result<BookDto>.Fail("Invalid published year", ErrorType.Validation);

            if (dto.CategoryId <= 0)
                return Result<BookDto>.Fail("Category is required", ErrorType.Validation);

            var book = new Book
            {
                Title = dto.Title,
                Author = dto.Author,
                Price = dto.Price,
                PublishedYear = dto.PublishedYear,
                CategoryId = dto.CategoryId
            };

            await _bookRepository.AddAsync(book);

            _logger.LogInformation("Book created: {Title}", book.Title);

            return Result<BookDto>.Ok(new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Price = book.Price,
                PublishedYear = book.PublishedYear,
                CategoryId = book.CategoryId
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while creating book");
            return Result<BookDto>.Fail("Internal server error", ErrorType.ServerError);
        }
    }

    
    public async Task<Result<List<BookDto>>> GetAllAsync()
    {
        try
        {
            var books = await _bookRepository.GetAllAsync();

            var result = books.Select(x => new BookDto
            {
                Id = x.Id,
                Title = x.Title,
                Author = x.Author,
                Price = x.Price,
                PublishedYear = x.PublishedYear,
                CategoryId = x.CategoryId}).ToList();

            _logger.LogInformation("Fetched all books. Count: {Count}", result.Count);

            return Result<List<BookDto>>.Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting all books");
            return Result<List<BookDto>>.Fail("Internal server error", ErrorType.ServerError);
        }
    }

    
    public async Task<Result<BookDto>> GetByIdAsync(int id)
    {
        try
        {
            var book = await _bookRepository.GetByIdAsync(id);

    
            return Result<BookDto>.Ok(new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Price = book.Price,
                PublishedYear = book.PublishedYear,
                CategoryId = book.CategoryId
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while getting book {Id}", id);
            return Result<BookDto>.Fail("Internal server error", ErrorType.ServerError);
        }
    }

    public async Task<Result<BookDto>> UpdateAsync(int id, UpdateBookDto dto)
    {
        try
        {
            var book = await _bookRepository.GetByIdAsync(id);

            if (string.IsNullOrWhiteSpace(dto.Title))
                return Result<BookDto>.Fail("Title is required", ErrorType.Validation);

            if (dto.Title.Length < 2)
                return Result<BookDto>.Fail("Title is too short", ErrorType.Validation);

            if (dto.Price <= 0)
                return Result<BookDto>.Fail("Price must be greater than 0", ErrorType.Validation);

            if (dto.PublishedYear < 1800 || dto.PublishedYear > DateTime.Now.Year)
                return Result<BookDto>.Fail("Invalid published year", ErrorType.Validation);

            if (dto.CategoryId <= 0)
                return Result<BookDto>.Fail("Category is required", ErrorType.Validation);

            book.Title = dto.Title;
            book.Author = dto.Author;
            book.Price = dto.Price;
            book.PublishedYear = dto.PublishedYear;
            book.CategoryId = dto.CategoryId;

            await _bookRepository.UpdateAsync(book);

            _logger.LogInformation("Book updated: {Id}", id);

            return Result<BookDto>.Ok(new BookDto
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Price = book.Price,
                PublishedYear = book.PublishedYear,
                CategoryId = book.CategoryId
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while updating book {Id}", id);
            return Result<BookDto>.Fail("Internal server error", ErrorType.ServerError);
        }
    }

    
    public async Task<Result<bool>> DeleteAsync(int id)
    {
        try
        {
            if (id <= 0)
                return Result<bool>.Fail("Invalid Id", ErrorType.Validation);

            var result = await _bookRepository.DeleteAsync(id);

            if (!result)
                return Result<bool>.Fail("Book not found", ErrorType.NotFound);

            _logger.LogInformation("Book deleted: {Id}", id);

            return Result<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while deleting book {Id}", id);
            return Result<bool>.Fail("Internal server error", ErrorType.ServerError);
        }
    }
}