using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Controllers;

[ApiController]
[Route("api/todos")]
public class TodoController : ControllerBase
{
    private readonly ITodoService _todoService;

    public TodoController(ITodoService todoService)
    {
        _todoService = todoService;
    }

    [HttpPost]
    public async Task<ActionResult<TodoResponse>> CreateTodoAsync([FromBody] CreateTodoRequest request)
    {
        var created = await _todoService.CreateTodoAsync(request);
        return CreatedAtAction(nameof(GetTodoByIdAsync), new { id = created.Id }, MapTodoResponse(created));
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TodoResponse>>> GetAllTodosAsync()
    {
        var todos = await _todoService.GetAllTodosAsync();
        return Ok(todos.Select(MapTodoResponse));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TodoResponse>> GetTodoByIdAsync(int id)
    {
        var todo = await _todoService.GetTodoByIdAsync(id);
        if (todo is null)
        {
            return NotFound();
        }

        return Ok(MapTodoResponse(todo));
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TodoResponse>> UpdateTodoAsync(int id, [FromBody] UpdateTodoRequest request)
    {
        var updatedTodo = await _todoService.UpdateTodoAsync(id, request);
        if (updatedTodo is null)
        {
            return NotFound();
        }

        return Ok(MapTodoResponse(updatedTodo));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteTodoAsync(int id)
    {
        var isDeleted = await _todoService.DeleteTodoAsync(id);
        if (!isDeleted)
        {
            return NotFound();
        }

        return NoContent();
    }

    private static TodoResponse MapTodoResponse(Todo todo)
    {
        return new TodoResponse
        {
            Id = todo.Id,
            Title = todo.Title,
            Description = todo.Description,
            IsCompleted = todo.IsCompleted,
            CreatedAt = todo.CreatedAt
        };
    }
}
