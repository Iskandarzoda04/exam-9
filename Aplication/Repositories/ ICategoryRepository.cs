using Domain.Entities;

namespace Aplication.Repositories;

public interface  ICategoryRepository
{
     Task<IQueryable<Category>> GetAllAsync();
    Task<Category?> GetByIdAsync(int id);
    Task<Category> AddAsync(Category category);
    Task<Category> UpdateAsync(Category category);
    Task<bool> DeleteAsync(int id);
}
