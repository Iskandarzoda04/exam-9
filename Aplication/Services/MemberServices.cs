using Aplication.DTOs.Member;
using Aplication.Interfaces;
using Aplication.Repositories;
using Application.Result;
using Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Aplication.Services;

public class MemberServices : IMemberService
{
    private readonly IMemberRepository _memberRepository;
    private readonly ILogger<MemberServices> _logger;

    public MemberServices(IMemberRepository memberRepository, ILogger<MemberServices> logger)
    {
        _memberRepository = memberRepository;
        _logger = logger;
    }


    public async Task<Result<MemberDto>> CreateAsync(CreateMemberDto dto)
    {
        try
        {
            if (dto == null)
                return Result<MemberDto>.Fail("Request is null", ErrorType.Validation);

            if (string.IsNullOrWhiteSpace(dto.FullName))
                return Result<MemberDto>.Fail("FullName is required", ErrorType.Validation);

            if (dto.FullName.Length < 2)
                return Result<MemberDto>.Fail("FullName is too short", ErrorType.Validation);

            if (string.IsNullOrWhiteSpace(dto.Email))
                return Result<MemberDto>.Fail("Email is required", ErrorType.Validation);

            if (!dto.Email.Contains("@"))
                return Result<MemberDto>.Fail("Invalid email format", ErrorType.Validation);

            var member = new Member
            {
                FullName = dto.FullName,
                Email = dto.Email,
                RegisteredAt = DateTime.UtcNow
            };

            await _memberRepository.AddAsync(member);

            _logger.LogInformation("Member created: {Email}", member.Email);

            return Result<MemberDto>.Ok(new MemberDto
            {
                Id = member.Id,
                FullName = member.FullName,
                Email = member.Email,
                RegisteredAt = member.RegisteredAt
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating member");
            return Result<MemberDto>.Fail("Internal server error", ErrorType.ServerError);
        }
    }

  
    public async Task<Result<List<MemberDto>>> GetAllAsync()
    {
        try
        {
            var members = await _memberRepository.GetAllAsync();

            var result = members.Select(x => new MemberDto
            {
                Id = x.Id,
                FullName = x.FullName,
                Email = x.Email,
                RegisteredAt = x.RegisteredAt
            }).ToList();

            _logger.LogInformation("Fetched members: {Count}", result.Count);

            return Result<List<MemberDto>>.Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching members");
            return Result<List<MemberDto>>.Fail("Internal server error", ErrorType.ServerError);
        }
    }

   
    public async Task<Result<MemberDto>> GetByIdAsync(int id)
    {
        try
        {

            var member = await _memberRepository.GetByIdAsync(id);

            if (member == null)
                return Result<MemberDto>.Fail("Member not found", ErrorType.NotFound);

            return Result<MemberDto>.Ok(new MemberDto
            {
                Id = member.Id,
                FullName = member.FullName,
                Email = member.Email,
                RegisteredAt = member.RegisteredAt
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting member {Id}", id);
            return Result<MemberDto>.Fail("Internal server error", ErrorType.ServerError);
        }
    }


    public async Task<Result<MemberDto>> UpdateAsync(int id, UpdateMemberDto dto)
    {
        try
        {
            var member = await _memberRepository.GetByIdAsync(id);

            if (member == null)
                return Result<MemberDto>.Fail("Member not found", ErrorType.NotFound);

            if (string.IsNullOrWhiteSpace(dto.FullName))
                return Result<MemberDto>.Fail("FullName is required", ErrorType.Validation);

            if (string.IsNullOrWhiteSpace(dto.Email))
                return Result<MemberDto>.Fail("Email is required", ErrorType.Validation);

            if (!dto.Email.Contains("@"))
                return Result<MemberDto>.Fail("Invalid email format", ErrorType.Validation);

            member.FullName = dto.FullName;
            member.Email = dto.Email;

            await _memberRepository.UpdateAsync(member);

            _logger.LogInformation("Member updated: {Id}", id);

            return Result<MemberDto>.Ok(new MemberDto
            {
                Id = member.Id,
                FullName = member.FullName,
                Email = member.Email,
                RegisteredAt = member.RegisteredAt
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating member {Id}", id);
            return Result<MemberDto>.Fail("Internal server error", ErrorType.ServerError);
        }
    }

    public async Task<Result<bool>> DeleteAsync(int id)
    {
        try
        {
            if (id <= 0)
                return Result<bool>.Fail("Invalid Id", ErrorType.Validation);

            var result = await _memberRepository.DeleteAsync(id);

            if (!result)
                return Result<bool>.Fail("Member not found", ErrorType.NotFound);

            _logger.LogInformation("Member deleted: {Id}", id);

            return Result<bool>.Ok(true);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting member {Id}", id);
            return Result<bool>.Fail("Internal server error", ErrorType.ServerError);
        }
    }
}