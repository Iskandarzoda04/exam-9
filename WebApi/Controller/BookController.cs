using Aplication.DTOs.Book;
using Aplication.Interfaces;
using Application.Result;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/books")]
public class BookController : ControllerBase
{
    private readonly IBookService _bookService;

    public BookController(IBookService bookService)
    {
        _bookService = bookService;
    }

    
    [HttpPost]
    public async Task<ActionResult<Result<BookDto>>> Create( CreateBookDto dto)
    {
        var result = await _bookService.CreateAsync(dto);
        return Ok(result);
    }

    
    [HttpGet]
    public async Task<ActionResult<Result<List<BookDto>>>> GetAll()
    {
        var result = await _bookService.GetAllAsync();
        return Ok(result);
    }

    
    [HttpGet("{id}")]
    public async Task<ActionResult<Result<BookDto>>> GetById(int id)
    {
        var result = await _bookService.GetByIdAsync(id);
        return Ok(result);
    }

  
    [HttpPut("{id}")]
    public async Task<ActionResult<Result<BookDto>>> Update(int id,  UpdateBookDto dto)
    {
        var result = await _bookService.UpdateAsync(id, dto);
        return Ok(result);
    }

   
    [HttpDelete("{id}")]
    public async Task<ActionResult<Result<bool>>> Delete(int id)
    {
        var result = await _bookService.DeleteAsync(id);
        return Ok(result);
    }
}