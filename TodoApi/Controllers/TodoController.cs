using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TodoApi.Mappers;
using TodoApi.Models.Requests;
using TodoApi.Services;

namespace TodoApi.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/todos")]
    public class TodoController : ControllerBase
    {
        private readonly ITodoService _todoService;
        private readonly ILogger<TodoController> _logger;

        public TodoController(ITodoService todoService, ILogger<TodoController> logger)
        {
            _todoService = todoService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTodo([FromBody] CreateTodoRequest request, CancellationToken cancellationToken)
        {
            var todo = request.ToEntity();

            var createdTodo = await _todoService.CreateTodoAsync(todo, cancellationToken);
            _logger.LogInformation("Controller created todo id: {TodoId}", createdTodo.Id);

            return CreatedAtAction(nameof(GetTodoById), new { id = createdTodo.Id }, createdTodo);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllTodos(CancellationToken cancellationToken)
        {
            var todos = await _todoService.GetAllTodosAsync(cancellationToken);
            return Ok(todos);
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetTodoById(int id, CancellationToken cancellationToken)
        {
            var todo = await _todoService.GetTodoByIdAsync(id, cancellationToken);
            if (todo == null)
            {
                return NotFound();
            }

            return Ok(todo);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateTodo(int id, [FromBody] UpdateTodoRequest request, CancellationToken cancellationToken)
        {
            var existingTodo = await _todoService.GetTodoByIdAsync(id, cancellationToken);
            if (existingTodo == null)
            {
                return NotFound();
            }

            var todoToUpdate = request.ToEntity(id, existingTodo.CreatedAt);

            var updated = await _todoService.UpdateTodoAsync(todoToUpdate, cancellationToken);
            if (!updated)
            {
                return NotFound();
            }

            _logger.LogInformation("Controller updated todo id: {TodoId}", id);
            return Ok(todoToUpdate);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteTodo(int id, CancellationToken cancellationToken)
        {
            var deleted = await _todoService.DeleteTodoAsync(id, cancellationToken);
            if (!deleted)
            {
                return NotFound();
            }

            _logger.LogInformation("Controller deleted todo id: {TodoId}", id);
            return NoContent();
        }
    }
}
