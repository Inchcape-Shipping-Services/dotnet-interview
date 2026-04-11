using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using TodoApi.Services;
using TodoApi.DTOs;
namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api")]
    public class TodoController : ControllerBase
    {
        private readonly ITodoService _todoService;

        // 1. Dependency Injection: Inject the interface, not the concrete class
        public TodoController(ITodoService todoService)
        {
            _todoService = todoService;
        }

        // 2. Use Proper HTTP Verbs (GET, POST, PUT, DELETE)
        [HttpGet]
        public IActionResult GetAll()
        {
            var todos = _todoService.GetAllTodos();
            return Ok(todos);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var todo = _todoService.GetTodoById(id);
            return todo == null ? NotFound() : Ok(todo);
        }

        [HttpPost]
        public IActionResult Create([FromBody] Todo todo)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var result = _todoService.CreateTodo(todo);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] UpdateTodoRequest request)
        {
            var existing = _todoService.GetTodoById(id);
            if (existing == null) return NotFound();

            var todo = new Todo
            {
                Title = request.Title,
                Description = request.Description,
                IsCompleted = request.IsCompleted
            };

            var result = _todoService.UpdateTodo(id, todo);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            var deleted = _todoService.DeleteTodo(id);
            if (!deleted) return NotFound();

            return NoContent(); // 4. Return 204 No Content for successful deletes
        }
    }
}