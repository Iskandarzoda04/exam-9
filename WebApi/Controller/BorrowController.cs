using Aplication.DTOs.Borrow;
using Aplication.Interfaces;
using Application.Result;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/borrows")]
public class BorrowController : ControllerBase
{
    private readonly IBorrowService _borrowService;

    public BorrowController(IBorrowService borrowService)
    {
        _borrowService = borrowService;
    }

   
    [HttpPost]
    public async Task<ActionResult<Result<BorrowDto>>> Create([FromBody] CreateBorrowDto dto)
    {
        var result = await _borrowService.CreateAsync(dto);
        return Ok(result);
    }

   
    [HttpGet]
    public async Task<ActionResult<Result<List<BorrowDto>>>> GetAll()
    {
        var result = await _borrowService.GetAllAsync();
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Result<BorrowDto>>> GetById(int id)
    {
        var result = await _borrowService.GetByIdAsync(id);
        return Ok(result);
    }


    [HttpPut("{id}")]
    public async Task<ActionResult<Result<BorrowDto>>> Update(int id, [FromBody] UpdateBorrowDto dto)
    {
        var result = await _borrowService.UpdateAsync(id, dto);
        return Ok(result);
    }

   
    [HttpDelete("{id}")]
    public async Task<ActionResult<Result<bool>>> Delete(int id)
    {
        var result = await _borrowService.DeleteAsync(id);
        return Ok(result);
    }
}