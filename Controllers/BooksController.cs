using Library.Application.DTOs;
using Library.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Library.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BooksController : ControllerBase
{
    private readonly IBookService _service;

    public BooksController(IBookService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> List()
    {
        var data = await _service.ListAsync();
        return Ok(data);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateBookDto dto)
    {
        await _service.AddAsync(dto);
        return Ok("Libro registrado");
    }
}
