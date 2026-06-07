using Domain.Entities;

namespace Aplication.Repositories;

public interface IBorrowRepository
{
     Task<IQueryable<Borrow>> GetAllAsync();
    Task<Borrow?> GetByIdAsync(int id);
    Task<Borrow> AddAsync(Borrow borrow);
    Task<Borrow> UpdateAsync(Borrow borrow);
    Task<bool> DeleteAsync(int id);
}
