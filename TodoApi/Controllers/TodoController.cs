using Microsoft.AspNetCore.Mvc;
using TodoApi.Models;
using TodoApi.Interfaces;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/[Action]")]
    public class TodoController : ControllerBase
    {
        private readonly ITodoService _todoService;
        public TodoController(ITodoService todoService)
        {
            _todoService = todoService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTodo([FromBody] Todo todo)
        {
            if (todo == null)
            {                
                return BadRequest("Todo must have values");
            }
            try
            {
                var result = await _todoService.CreateTodo(todo);
                if (result)
                {
                    return Ok(new { message = "Todo Added Successfully" });
                }
                return Problem("Sorry internal error occured");
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetTodo()
        {
            try
            {
                var todos = await _todoService.GetAllTodos();
                return Ok(todos);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetTodo(int id)
        {
            try
            {
                var todo = await _todoService.GetTodoById(id);
                if (todo == null)
                {
                    return NotFound(new{message = $"Todo with Id {id} was not found."});
                }
                return Ok(todo);
                    
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpPut]
        public async Task<IActionResult> UpdateTodo([FromBody] UpdateTodoRequest request)
        {
            if (request == null)
            {                
                return BadRequest("Request must have values");
            }
            try
            {
                var existingTodo = await _todoService.GetTodoById(request.Id);
                if (existingTodo == null)
                {
                    return NotFound(new{message = $"Todo with Id {request.Id} was not found."});
                }

                var todo = new Todo
                {
                    Title = request.Title,
                    Description = request.Description,
                    IsCompleted = request.IsCompleted
                };
                
                var result = await _todoService.UpdateTodo(request.Id, todo);
                if (result)
                {
                    return Ok(new { message = "Todo Updated Successfully" });
                }
                return Problem("Sorry internal error occured");
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodo(int id)
        {
            if (id == 0) return BadRequest(new { message = "Todo Id is required" });
            try
            {
                var result = await _todoService.DeleteTodo(id);
                if (result)
                {
                    return Ok(new { message = "Todo deleted successfully" });
                }
                return NotFound(new{message = $"Todo with Id {id} was not found."});
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }
    }

    public class UpdateTodoRequest
    {
        public int Id { get; set; }
        public string Title { get; set; } = String.Empty;
        public string Description { get; set; } = String.Empty;
        public bool IsCompleted { get; set; }
    }
}
