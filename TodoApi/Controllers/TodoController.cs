using Microsoft.AspNetCore.Mvc;
using TodoApi.Dtos;
using TodoApi.Services;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/todos")]
    public class TodoController : ControllerBase
    {
        private readonly ITodoService _todoService;
        private readonly ILogger<TodoController> _logger;
        public TodoController(ITodoService todoService, ILogger<TodoController> logger)
        {
            _todoService = todoService;
            _logger=logger;
        }

        [HttpPost("CreateTodo")]
        public async Task<IActionResult> CreateTodo([FromBody] CreateTodoRequestDto inputDto)
        {
            _logger.LogInformation( "Creating todo with title {Title}",inputDto.Title);
            var result = await _todoService.CreateAsync(inputDto);
            if(result == null)
            {
                _logger.LogWarning("Error Ocurred While creating Todo : {Title}", inputDto.Title);
                return NotFound(new { Message = "Error Ocurred While creating Todo" });
            }
            _logger.LogInformation("Todo created successfully with Id {TodoId}",result.Id);

            return Ok(result);
        }

        [HttpGet("GetAllTodos")]
        public async Task<IActionResult> GetAllTodos()
        {
            _logger.LogInformation("Fetching all todos");

            var todos = await _todoService.GetAllAsync();

            _logger.LogInformation("Fetched {Count} todos", todos.Count);

            return Ok(todos);
        }

        [HttpGet("GetTodoById{id:int}")]
        public async Task<IActionResult> GetTodoById(int id)
        {
            _logger.LogInformation("Fetching todo with Id {TodoId}", id);

            var todo = await _todoService.GetByIdAsync(id);

            if (todo == null)
            {
                _logger.LogWarning("Todo not found with Id {TodoId}", id);
                return NotFound(new { Message = "Todo not found" });
            }

            return Ok(todo);
        }

        [HttpPut("UpdateTodo{id:int}")]
        public async Task<IActionResult> UpdateTodo([FromBody] UpdateTodoRequestDto request)
        {
            _logger.LogInformation( "Updating todo with Id {TodoId}",request.Id);

            var result = await _todoService.UpdateAsync(request.Id, request);
            _logger.LogInformation("Todo updated successfully with Id {TodoId}",request.Id);
            return Ok(result);
        }

        [HttpDelete("DeleteTodo{id:int}")]
        public async Task<IActionResult> DeleteTodo(int id)
        {
            _logger.LogInformation("Deleting todo with Id {TodoId}",id);
            var result = await _todoService.DeleteAsync(id);
            if (result)
            {
                _logger.LogInformation("Todo deleted successfully with Id {TodoId}",id);
                return Ok(new { message = "Todo deleted successfully" });
            }
            _logger.LogWarning("Delete failed. Todo not found with Id {TodoId}",id);
            throw new KeyNotFoundException("Todo not found");
        }
    }
}
