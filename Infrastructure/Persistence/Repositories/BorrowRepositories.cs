using Aplication.Repositories;
using Domain.Entities;

namespace Infrastructure.Persistence.Repositories;

public class BorrowRepository(AppDbContext context) : IBorrowRepository
{
    public async Task<Borrow> AddAsync(Borrow borrow)
    {
        await context.Borrows.AddAsync(borrow);
        await context.SaveChangesAsync();
        return borrow;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var borrow = await context.Borrows.FindAsync(id);

        if (borrow == null)
            return false;

        context.Borrows.Remove(borrow);
        await context.SaveChangesAsync();
        return true;
    }

    public async Task<IQueryable<Borrow>> GetAllAsync()
    {
        return await Task.FromResult(context.Borrows.AsQueryable());
    }

    public async Task<Borrow?> GetByIdAsync(int id)
    {
        return await context.Borrows.FindAsync(id);
    }

    public async Task<Borrow> UpdateAsync(Borrow borrow)
    {
        context.Borrows.Update(borrow);
        await context.SaveChangesAsync();
        return borrow;
    }
}