using Aplication.DTOs.Analytic;
using Aplication.DTOs.Book;
using Aplication.Interfaces;
using Application.Result;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/analytics")]
public class AnalyticsController : ControllerBase
{
    private readonly IAnalyticsService _service;

    public AnalyticsController(IAnalyticsService service)
    {
        _service = service;
    }


    [HttpGet("books/filter")]
    public async Task<ActionResult<Result<PagedResult<BookDto>>>> GetBooksFilter( BookFilterDto dto)
    {
        var result = await _service.GetBooksFilterAsync(dto);
        return Ok(result);
    }

    
    [HttpGet("books/statistics")]
    public async Task<ActionResult<Result<BookStatisticsDto>>> GetBookStatistics()
    {
        var result = await _service.GetBookStatisticsAsync();
        return Ok(result);
    }


    [HttpGet("categories/with-books")]
    public async Task<ActionResult<Result<List<CategoryWithBooksDto>>>> GetCategoriesWithBooks()
    {
        var result = await _service.GetCategoriesWithBooksAsync();
        return Ok(result);
    }

    
    [HttpGet("borrows/active")]
    public async Task<ActionResult<Result<List<ActiveBorrowDto>>>> GetActiveBorrows()
    {
        var result = await _service.GetActiveBorrowsAsync();
        return Ok(result);
    }

    [HttpGet("borrows/history")]
    public async Task<ActionResult<Result<List<BorrowHistoryDto>>>> GetBorrowHistory( int memberId)
    {
        var result = await _service.GetBorrowHistoryAsync(memberId);
        return Ok(result);
    }


    [HttpGet("books/top-borrowed")]
    public async Task<ActionResult<Result<List<TopBorrowedBookDto>>>> GetTopBorrowedBooks()
    {
        var result = await _service.GetTopBorrowedBooksAsync();
        return Ok(result);
    }

    [HttpGet("reports/monthly-borrows")]
    public async Task<ActionResult<Result<List<MonthlyBorrowDto>>>> GetMonthlyBorrows()
    {
        var result = await _service.GetMonthlyBorrowsAsync();
        return Ok(result);
    }

  
    [HttpGet("books/details/{id}")]
    public async Task<ActionResult<Result<BookDetailsDto>>> GetBookDetails(int id)
    {
        var result = await _service.GetBookDetailsAsync(id);
        return Ok(result);
    }

    
    [HttpGet("members/top-readers")]
    public async Task<ActionResult<Result<List<TopReaderDto>>>> GetTopReaders()
    {
        var result = await _service.GetTopReadersAsync();
        return Ok(result);
    }


    [HttpGet("dashboard/statistics")]
    public async Task<ActionResult<Result<DashboardStatisticsDto>>> GetDashboardStatistics()
    {
        var result = await _service.GetDashboardStatisticsAsync();
        return Ok(result);
    }
}