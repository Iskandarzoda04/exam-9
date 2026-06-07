using Aplication.DTOs.Analytic;
using Aplication.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class AnalyticsRepository : IAnalyticsRepository
{
    private readonly AppDbContext _context;

    public AnalyticsRepository(AppDbContext context)
    {
        _context = context;
    }

  
    public async Task<List<Book>> GetBooksWithFilterAsync(BookFilterDto dto)
    {
        var q = _context.Books.AsQueryable();

        if (!string.IsNullOrWhiteSpace(dto.SearchTerm))
            q = q.Where(x => x.Title.Contains(dto.SearchTerm) || x.Author.Contains(dto.SearchTerm));

        if (dto.CategoryId != null)
            q = q.Where(x => x.CategoryId == dto.CategoryId);

        if (dto.MinPrice != null)
            q = q.Where(x => x.Price >= dto.MinPrice);

        if (dto.MaxPrice != null)
            q = q.Where(x => x.Price <= dto.MaxPrice);

        var skip = (dto.Page - 1) * dto.PageSize;

        return await q
            .Skip(skip)
            .Take(dto.PageSize)
            .ToListAsync();
    }


       public async Task<int> GetFilteredBooksCountAsync(BookFilterDto dto)
    {
        var query = _context.Books.AsQueryable();

        if (!string.IsNullOrWhiteSpace(dto.SearchTerm))
            query = query.Where(x => x.Title.Contains(dto.SearchTerm) || x.Author.Contains(dto.SearchTerm));

        if (dto.CategoryId != null)
            query = query.Where(x => x.CategoryId == dto.CategoryId);

        if (dto.MinPrice != null)
            query = query.Where(x => x.Price >= dto.MinPrice);

        if (dto.MaxPrice != null)
            query = query.Where(x => x.Price <= dto.MaxPrice);

        return await query.CountAsync();
    }

  public async Task<BookStatisticsDto> GetBookStatisticsAsync()
{
    var totalBooks = await _context.Books.CountAsync();

    return new BookStatisticsDto
    {
        TotalBooks = totalBooks,
        TotalBorrows = await _context.Borrows.CountAsync(),
        AveragePrice = totalBooks == 0 ? 0 : await _context.Books.AverageAsync(x => x.Price)
    };
}
  
    public async Task<List<Category>> GetCategoriesWithBooksAsync()
    {
        return await _context.Categories.ToListAsync();
    }

   
    public async Task<List<Borrow>> GetActiveBorrowsAsync()
    {
        return await _context.Borrows
            .Where(x => x.ReturnDate == null)
            .ToListAsync();
    }

   
    public async Task<List<Borrow>> GetBorrowHistoryAsync(int memberId)
    {
        return await _context.Borrows
            .Where(x => x.MemberId == memberId)
            .ToListAsync();
    }

    public async Task<List<Book>> GetTopBorrowedBooksAsync()
    {
        return await _context.Books
            .OrderByDescending(x => x.Borrows.Count)
            .Take(5)
            .ToListAsync();
    }

  
    public async Task<List<MonthlyBorrowDto>> GetMonthlyBorrowsAsync()
    {
        return await _context.Borrows
            .GroupBy(x => new {  x.BorrowDate.Month })
            .Select(g => new MonthlyBorrowDto
            {
                Month = $"{g.Key.Month}",
                Count = g.Count()
            })
            .ToListAsync();
    }

        public async Task<List<Member>> GetTopReadersAsync()
    {
        return await _context.Members
            .OrderByDescending(x => x.Borrows.Count)
            .Take(3)
            .ToListAsync();
    }

  
    public async Task<DashboardStatisticsDto> GetDashboardStatisticsAsync()
    {
        return new DashboardStatisticsDto
        {
            TotalBooks = await _context.Books.CountAsync(),
            TotalMembers = await _context.Members.CountAsync(),
            ActiveBorrows = await _context.Borrows.CountAsync(x => x.ReturnDate == null)
        };
    }

  
    public async Task<BookDetailsDto?> GetBookDetailsAsync(int id)
    {
        return await _context.Books
            .Where(x => x.Id == id)
            .Select(x => new BookDetailsDto
            {
                Id = x.Id,
                Title = x.Title,
                Category = x.Category.Name,
                Borrows = x.Borrows.Select(b => new BorrowHistoryDto
                {
                    BookTitle = x.Title,
                    BorrowDate = b.BorrowDate,
                    ReturnDate = b.ReturnDate
                }).ToList()
            })
            .FirstOrDefaultAsync();
    }
}