using Domain.Entities;

namespace Aplication.Repositories;

public interface  IMemberRepository
{
      Task<IQueryable<Member>> GetAllAsync();
     Task<Member?> GetByIdAsync(int id);
    Task<Member> AddAsync(Member member);
    Task<Member> UpdateAsync(Member member);
    Task<bool> DeleteAsync(int id);
}
