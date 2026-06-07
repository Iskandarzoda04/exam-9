using Aplication.DTOs.Analytic;
using Aplication.DTOs.Book;
using Aplication.Interfaces;
using Aplication.Repositories;
using Application.Result;
using Microsoft.Extensions.Logging;

namespace Aplication.Services;

public class AnalyticsServices : IAnalyticsService
{
    private readonly IAnalyticsRepository _repo;
    private readonly ILogger<AnalyticsServices> _logger;

    public AnalyticsServices(IAnalyticsRepository repo, ILogger<AnalyticsServices> logger)
    {
        _repo = repo;
        _logger = logger;
    }

    public async Task<Result<List<ActiveBorrowDto>>> GetActiveBorrowsAsync()
    {
        try
        {
            var data = await _repo.GetActiveBorrowsAsync();

            var result = data.Select(x => new ActiveBorrowDto
            {
                BookTitle = x.Book.Title,
                MemberName = x.Member.FullName,
                BorrowDate = x.BorrowDate
            }).ToList();

            return Result<List<ActiveBorrowDto>>.Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Active borrows error");
            return Result<List<ActiveBorrowDto>>.Fail("Server error", ErrorType.ServerError);
        }
    }

    public async Task<Result<BookDetailsDto>> GetBookDetailsAsync(int id)
    {
        try
        {
            
            var book = await _repo.GetBookDetailsAsync(id);

            return book == null
                ? Result<BookDetailsDto>.Fail("Book not found", ErrorType.NotFound)
                : Result<BookDetailsDto>.Ok(book);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Book details error: {Id}", id);
            return Result<BookDetailsDto>.Fail("Server error", ErrorType.ServerError);
        }
    }

    public async Task<Result<PagedResult<BookDto>>> GetBooksFilterAsync(BookFilterDto dto)
    {
        try
        {
            if (dto.Page <= 0 || dto.PageSize <= 0)
                return Result<PagedResult<BookDto>>.Fail("Invalid pagination", ErrorType.Validation);

            var books = await _repo.GetBooksWithFilterAsync(dto);

            var mapped = books.Select(x => new BookDto
            {
                Id = x.Id,
                Title = x.Title,
                Author = x.Author,
                Price = x.Price
            }).ToList();

            var total = await _repo.GetFilteredBooksCountAsync(dto);

            var result = PagedResult<BookDto>.Ok(mapped, total, dto.Page, dto.PageSize);

            return Result<PagedResult<BookDto>>.Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Books filter error");
            return Result<PagedResult<BookDto>>.Fail("Server error", ErrorType.ServerError);
        }
    }

    public async Task<Result<BookStatisticsDto>> GetBookStatisticsAsync()
    {
        try
        {
            var data = await _repo.GetBookStatisticsAsync();
            return Result<BookStatisticsDto>.Ok(data);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Book statistics error");
            return Result<BookStatisticsDto>.Fail("Server error", ErrorType.ServerError);
        }
    }

    public async Task<Result<List<BorrowHistoryDto>>> GetBorrowHistoryAsync(int memberId)
    {
        try
        {
            if (memberId <= 0)
                return Result<List<BorrowHistoryDto>>.Fail("Invalid member id", ErrorType.Validation);

            var data = await _repo.GetBorrowHistoryAsync(memberId);
            return Result<List<BorrowHistoryDto>>.Ok(data);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Borrow history error");
            return Result<List<BorrowHistoryDto>>.Fail("Server error", ErrorType.ServerError);
        }
    }

public async Task<Result<List<CategoryWithBooksDto>>> GetCategoriesWithBooksAsync()
{
    try
    {
        var data = await _repo.GetCategoriesWithBooksAsync();

        var result = data.Select(c => new CategoryWithBooksDto
        {
            CategoryId = c.Id,
            CategoryName = c.Name,
            Books = c.Books.Select(b => new BookDto
            {
                Id = b.Id,
                Title = b.Title,
                Author = b.Author,
                Price = b.Price
            }).ToList()
        }).ToList();

        return Result<List<CategoryWithBooksDto>>.Ok(result);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Categories error");
        return Result<List<CategoryWithBooksDto>>.Fail("Server error", ErrorType.ServerError);
    }
}
    public async Task<Result<DashboardStatisticsDto>> GetDashboardStatisticsAsync()
    {
        try
        {
            var data = await _repo.GetDashboardStatisticsAsync();
            return Result<DashboardStatisticsDto>.Ok(data);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Dashboard error");
            return Result<DashboardStatisticsDto>.Fail("Server error", ErrorType.ServerError);
        }
    }

    public async Task<Result<List<MonthlyBorrowDto>>> GetMonthlyBorrowsAsync()
    {
        try
        {
            var data = await _repo.GetMonthlyBorrowsAsync();
            return Result<List<MonthlyBorrowDto>>.Ok(data);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Monthly borrows error");
            return Result<List<MonthlyBorrowDto>>.Fail("Server error", ErrorType.ServerError);
        }
    }

public async Task<Result<List<TopBorrowedBookDto>>> GetTopBorrowedBooksAsync()
{
    try
    {
        var data = await _repo.GetTopBorrowedBooksAsync();

        var result = data.Select(x => new TopBorrowedBookDto
        {
            BookTitle = x.Title,
            TotalBorrows = x.Borrows.Count
        }).ToList();

        return Result<List<TopBorrowedBookDto>>.Ok(result);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Top borrowed books error");
        return Result<List<TopBorrowedBookDto>>.Fail("Server error", ErrorType.ServerError);
    }
}
public async Task<Result<List<TopReaderDto>>> GetTopReadersAsync()
{
    try
    {
        var data = await _repo.GetTopReadersAsync();

        var result = data.Select(x => new TopReaderDto
        {
            MemberId = x.Id,
            MemberName = x.FullName,
            TotalBooksRead = x.Borrows.Count
        }).ToList();

        return Result<List<TopReaderDto>>.Ok(result);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Top readers error");
        return Result<List<TopReaderDto>>.Fail("Server error", ErrorType.ServerError);
    }
}
}