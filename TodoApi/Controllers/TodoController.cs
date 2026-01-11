using Microsoft.AspNetCore.Mvc;
using TodoApi.DTOs;
using TodoApi.Exceptions;
using TodoApi.Services;

namespace TodoApi.Controllers;

[ApiController]
[Route("api")]
public class TodoController(ITodoService todoService, IValidationService validationService) : ControllerBase
{
    [HttpPost("createTodo")]
    public async Task<IActionResult> CreateTodo([FromBody] CreateTodoRequest request)
    {
        var validationResult = validationService.Validate(request);
        if (!validationResult.IsValid)
        {
            throw new TodoValidationException(string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }

        var result = await todoService.CreateAsync(request);
        return Ok(result);
    }

    [HttpPost("getTodo")]
    public async Task<IActionResult> GetTodo([FromBody] GetTodoRequest request)
    {
        var validationResult = validationService.Validate(request);
        if (!validationResult.IsValid)
        {
            throw new TodoValidationException(string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }

        if (request.Id.HasValue)
        {
            var todo = await todoService.GetByIdAsync(request.Id.Value);
            if (todo == null)
            {
                return NotFound();
            }
            return Ok(todo);
        }
        else
        {
            var todos = await todoService.GetAllAsync();
            return Ok(todos);
        }
    }

    [HttpPost("updateTodo")]
    public async Task<IActionResult> UpdateTodo([FromBody] UpdateTodoRequest request)
    {
        var validationResult = validationService.Validate(request);
        if (!validationResult.IsValid)
        {
            throw new TodoValidationException(string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }

        var result = await todoService.UpdateAsync(request.Id, request);
        return Ok(result);
    }

    [HttpPost("deleteTodo")]
    public async Task<IActionResult> DeleteTodo([FromBody] DeleteTodoRequest request)
    {
        var validationResult = validationService.Validate(request);
        if (!validationResult.IsValid)
        {
            throw new TodoValidationException(string.Join("; ", validationResult.Errors.Select(e => e.ErrorMessage)));
        }

        var result = await todoService.DeleteAsync(request.Id);
        if (result)
        {
            return Ok(new { message = "Todo deleted successfully" });
        }
        return NotFound();
    }
}