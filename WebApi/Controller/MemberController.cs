using Aplication.DTOs.Member;
using Aplication.Interfaces;
using Application.Result;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/members")]
public class MemberController : ControllerBase
{
    private readonly IMemberService _memberService;

    public MemberController(IMemberService memberService)
    {
        _memberService = memberService;
    }

   
    [HttpPost]
    public async Task<ActionResult<Result<MemberDto>>> Create([FromBody] CreateMemberDto dto)
    {
        var result = await _memberService.CreateAsync(dto);
        return Ok(result);
    }

   
    [HttpGet]
    public async Task<ActionResult<Result<List<MemberDto>>>> GetAll()
    {
        var result = await _memberService.GetAllAsync();
        return Ok(result);
    }

   
    [HttpGet("{id}")]
    public async Task<ActionResult<Result<MemberDto>>> GetById(int id)
    {
        var result = await _memberService.GetByIdAsync(id);
        return Ok(result);
    }

   
    [HttpPut("{id}")]
    public async Task<ActionResult<Result<MemberDto>>> Update(int id, [FromBody] UpdateMemberDto dto)
    {
        var result = await _memberService.UpdateAsync(id, dto);
        return Ok(result);
    }

   
    [HttpDelete("{id}")]
    public async Task<ActionResult<Result<bool>>> Delete(int id)
    {
        var result = await _memberService.DeleteAsync(id);
        return Ok(result);
    }
}