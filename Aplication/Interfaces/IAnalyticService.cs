using Aplication.DTOs.Analytic;
using Aplication.DTOs.Book;
using Application.Result;

namespace Aplication.Interfaces;

public interface IAnalyticsService
{
 
    Task<Result<PagedResult<BookDto>>> GetBooksFilterAsync(BookFilterDto dto);
    Task<Result<BookStatisticsDto>> GetBookStatisticsAsync();
    Task<Result<List<CategoryWithBooksDto>>> GetCategoriesWithBooksAsync();
    Task<Result<List<ActiveBorrowDto>>> GetActiveBorrowsAsync();
    Task<Result<List<BorrowHistoryDto>>> GetBorrowHistoryAsync(int memberId);
    Task<Result<List<TopBorrowedBookDto>>> GetTopBorrowedBooksAsync();
    Task<Result<List<MonthlyBorrowDto>>> GetMonthlyBorrowsAsync();
    Task<Result<BookDetailsDto>> GetBookDetailsAsync(int id);
    Task<Result<List<TopReaderDto>>> GetTopReadersAsync();
    Task<Result<DashboardStatisticsDto>> GetDashboardStatisticsAsync();
}