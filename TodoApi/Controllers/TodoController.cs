using Microsoft.AspNetCore.Mvc;
using TodoApi.DTOs;
using TodoApi.Interfaces;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoController : ControllerBase
{
    private readonly ITodoService _todoService;

    public TodoController(ITodoService todoService)
    {
        _todoService = todoService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoResponse>>> GetAll()
    {
        var todos = await _todoService.GetAllAsync();

        return Ok(todos);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TodoResponse>> GetById(int id)
    {
        var todo = await _todoService.GetByIdAsync(id);

        return Ok(todo);
    }

    [HttpPost]
    public async Task<ActionResult<TodoResponse>> Create(
        [FromBody] CreateTodoRequest request)
    {
        var todo = await _todoService.CreateAsync(request);

        return CreatedAtAction(
            nameof(GetById),
            new { id = todo.Id },
            todo);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TodoResponse>> Update(
        int id,
        [FromBody] UpdateTodoRequest request)
    {
        var todo = await _todoService.UpdateAsync(
            id,
            request);

        return Ok(todo);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _todoService.DeleteAsync(id);

        return NoContent();
    }
}