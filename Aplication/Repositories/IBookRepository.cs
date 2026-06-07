using Domain.Entities;

namespace Aplication.Repositories;

public interface IBookRepository
{
    Task<IQueryable<Book>> GetAllAsync();
    Task<Book?> GetByIdAsync(int id);
    Task<Book> AddAsync(Book book);
    Task<Book> UpdateAsync(Book book);
    Task<bool> DeleteAsync(int id);
}
