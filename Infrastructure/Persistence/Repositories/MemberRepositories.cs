using Aplication.Repositories;
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence.Repositories;

public class MemberRepository(AppDbContext context) : IMemberRepository
{
    public async Task<IQueryable<Member>> GetAllAsync()
    {
        return await Task.FromResult(context.Members.AsQueryable());
    }

    public async Task<Member?> GetByIdAsync(int id)
    {
        return await context.Members.FindAsync(id);
    }

    public async Task<Member> AddAsync(Member member)
    {
        await context.Members.AddAsync(member);
        await context.SaveChangesAsync();
        return member;
    }

    public async Task<Member> UpdateAsync(Member member)
    {
        context.Members.Update(member);
        await context.SaveChangesAsync();
        return member;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var member = await context.Members.FindAsync(id);

        if (member == null)
            return false;

        context.Members.Remove(member);
        await context.SaveChangesAsync();
        return true;
    }
}