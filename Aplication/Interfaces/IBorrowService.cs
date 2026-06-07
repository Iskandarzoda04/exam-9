using Aplication.DTOs.Borrow;
using Application.Result;

namespace Aplication.Interfaces;

public interface IBorrowService
{
     Task<Result<List<BorrowDto>>> GetAllAsync();
    Task<Result<BorrowDto>> GetByIdAsync(int id);
    Task<Result<BorrowDto>> CreateAsync(CreateBorrowDto dto);
    Task<Result<BorrowDto>> UpdateAsync(int id, UpdateBorrowDto dto);
    Task<Result<bool>> DeleteAsync(int id);

}
