using Aplication.DTOs.Analytic;
using Domain.Entities;

namespace Aplication.Repositories;

public interface IAnalyticsRepository
{
    
    Task<List<Book>> GetBooksWithFilterAsync(BookFilterDto dto);
    Task<BookStatisticsDto> GetBookStatisticsAsync();
    Task<List<Category>> GetCategoriesWithBooksAsync();
    Task<List<Borrow>> GetActiveBorrowsAsync();
    Task<List<Borrow>> GetBorrowHistoryAsync(int memberId);
    Task<List<Book>> GetTopBorrowedBooksAsync();
    Task<List<MonthlyBorrowDto>> GetMonthlyBorrowsAsync();
    Task<BookDetailsDto?> GetBookDetailsAsync(int id);
    Task<List<Member>> GetTopReadersAsync();
    Task<DashboardStatisticsDto> GetDashboardStatisticsAsync();
    Task<int> GetFilteredBooksCountAsync(BookFilterDto dto);

}