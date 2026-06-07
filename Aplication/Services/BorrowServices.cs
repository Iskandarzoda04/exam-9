using Aplication.DTOs.Borrow;
using Aplication.Interfaces;
using Aplication.Repositories;
using Application.Result;
using Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Aplication.Services;

public class BorrowServices : IBorrowService
{
 
     private readonly IBorrowRepository _borrowRepository;
    private readonly ILogger<BorrowServices> _logger;

    public BorrowServices(IBorrowRepository borrowRepository, ILogger<BorrowServices> logger)
    {
        _borrowRepository = borrowRepository;
        _logger = logger;
    }

   
    public async Task<Result<BorrowDto>> CreateAsync(CreateBorrowDto dto)
    {
        try
        {
            if (dto == null)
                return Result<BorrowDto>.Fail("Request is null", ErrorType.Validation);

            if (dto.BookId <= 0)
                return Result<BorrowDto>.Fail("Invalid BookId", ErrorType.Validation);

            if (dto.MemberId <= 0)
                return Result<BorrowDto>.Fail("Invalid MemberId", ErrorType.Validation);


            var borrow = new Borrow
            {
                BookId = dto.BookId,
                MemberId = dto.MemberId,
                BorrowDate = DateTime.UtcNow
            };

            await _borrowRepository.AddAsync(borrow);

            _logger.LogInformation("Borrow created: BookId={BookId}, MemberId={MemberId}",dto.BookId, dto.MemberId);
                

            return Result<BorrowDto>.Ok(new BorrowDto
            {
                Id = borrow.Id,
                BookId = borrow.BookId,
                MemberId = borrow.MemberId,
                BorrowDate = borrow.BorrowDate,
                ReturnDate = borrow.ReturnDate
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating borrow");
            return Result<BorrowDto>.Fail("Internal server error", ErrorType.ServerError);
        }
    }

   
    public async Task<Result<List<BorrowDto>>> GetAllAsync()
    {
        try
        {
            var borrows = await _borrowRepository.GetAllAsync();

            var result = borrows.Select(x => new BorrowDto
            {
                Id = x.Id,
                BookId = x.BookId,
                MemberId = x.MemberId,
                BorrowDate = x.BorrowDate,
                ReturnDate = x.ReturnDate
            }).ToList();

            _logger.LogInformation("Fetched borrows: {Count}", result.Count);

            return Result<List<BorrowDto>>.Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching borrows");
            return Result<List<BorrowDto>>.Fail("Internal server error", ErrorType.ServerError);
        }
    }

 
    public async Task<Result<BorrowDto>> GetByIdAsync(int id)
    {
        try
        {
            if (id <= 0)
                return Result<BorrowDto>.Fail("Invalid Id", ErrorType.Validation);

            var borrow = await _borrowRepository.GetByIdAsync(id);

            if (borrow == null)
                return Result<BorrowDto>.Fail("Borrow not found", ErrorType.NotFound);

            return Result<BorrowDto>.Ok(new BorrowDto
            {
                Id = borrow.Id,
                BookId = borrow.BookId,
                MemberId = borrow.MemberId,
                BorrowDate = borrow.BorrowDate,
                ReturnDate = borrow.ReturnDate
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting borrow {Id}", id);
            return Result<BorrowDto>.Fail("Internal server error", ErrorType.ServerError);
        }
    }

  
    public async Task<Result<BorrowDto>> UpdateAsync(int id, UpdateBorrowDto dto)
    {
        try
        {
            var borrow = await _borrowRepository.GetByIdAsync(id);

            if (borrow == null)
                return Result<BorrowDto>.Fail("Borrow not found", ErrorType.NotFound);

            borrow.ReturnDate = dto.ReturnDate;

            await _borrowRepository.UpdateAsync(borrow);

            _logger.LogInformation("Borrow updated: {Id}", id);

            return Result<BorrowDto>.Ok(new BorrowDto
            {
                Id = borrow.Id,
                BookId = borrow.BookId,
                MemberId = borrow.MemberId,
                BorrowDate = borrow.BorrowDate,
                ReturnDate = borrow.ReturnDate
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating borrow {Id}", id);
            return Result<BorrowDto>.Fail("Internal server error", ErrorType.ServerError);
        }
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        try
        {
            if (id <= 0)
                return Result<bool>.Fail("Invalid Id", ErrorType.Validation);

            var result = await _borrowRepository.DeleteAsync(id);

            if (!result)
                return Result<bool>.Fail("Borrow not found", ErrorType.NotFound);

            _logger.LogInformation("Borrow deleted: {Id}", id);

            return Result<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting borrow {Id}", id);
            return Result<bool>.Fail("Internal server error", ErrorType.ServerError);
        }
    }
}