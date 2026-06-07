using Aplication.DTOs.Member;
using Application.Result;

namespace Aplication.Interfaces;

public interface  IMemberService
{
     Task<Result<List<MemberDto>>> GetAllAsync();
    Task<Result<MemberDto>> GetByIdAsync(int id);
    Task<Result<MemberDto>> CreateAsync(CreateMemberDto dto);
    Task<Result<MemberDto>> UpdateAsync(int id, UpdateMemberDto dto);
    Task<Result<bool>> DeleteAsync(int id);
}
