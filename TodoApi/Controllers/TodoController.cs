using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Caching.Distributed;
using System.Text.Json;
using TodoApi.Models;
using TodoApi.Services;

namespace TodoApi.Controllers
{
    [ApiController]
    [Route("api/todo")]
    [Authorize]
    public class TodoController : ControllerBase
    {
        private readonly ITodoService _todoService;
        private readonly IDistributedCache _cache;
        private readonly TimeSpan _cacheDuration;
        private readonly ICacheKeyProvider _keyProvider;
        private readonly IStampService _stampService;
        private readonly ILogger<TodoController> _logger;

        public TodoController(ITodoService todoService, IDistributedCache cache, IConfiguration configuration, ICacheKeyProvider keyProvider, IStampService stampService)
        {
            _todoService = todoService;
            _cache = cache;
            var seconds = configuration.GetValue<int>("Caching:TodoCacheDurationSeconds", 30);
            _cacheDuration = TimeSpan.FromSeconds(seconds);
            _keyProvider = keyProvider;
            _stampService = stampService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateTodo([FromBody] TodoDto request)
        {
            try
            {
                var todo = new Todo
                {
                    Id = 0,
                    Title = request.Title,
                    Description = request.Description,
                    IsCompleted = request.IsCompleted
                };

                var result = await _todoService.CreateTodoAsync(todo);
                // Bump stamp to invalidate related keys
                await _stampService.BumpStampAsync();
                _logger.LogInformation("Created todo with id {Id}", result.Id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating todo");
                return BadRequest(ex.Message);
            }
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var cacheKey = await _keyProvider.GetListKeyAsync();
                var cached = await _cache.GetStringAsync(cacheKey);
                List<Todo>? todos = null;
                if (cached == null)
                {
                    _logger.LogDebug("Cache miss for key {Key}", cacheKey);
                    todos = await _todoService.GetAllTodosAsync();
                    var json = JsonSerializer.Serialize(todos);
                    var options = new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = _cacheDuration };
                    await _cache.SetStringAsync(cacheKey, json, options);
                }
                else
                {
                    _logger.LogDebug("Cache hit for key {Key}", cacheKey);
                    todos = JsonSerializer.Deserialize<List<Todo>>(cached);
                }

                return Ok(todos ?? new List<Todo>());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting todos");
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById([FromRoute] int id)
        {
            try
            {
                var cacheKey = await _keyProvider.GetItemKeyAsync(id);
                var cached = await _cache.GetStringAsync(cacheKey);
                Todo? todo = null;
                if (cached == null)
                {
                    _logger.LogDebug("Cache miss for key {Key}", cacheKey);
                    todo = await _todoService.GetTodoByIdAsync(id);
                    if (todo == null)
                        return NotFound();

                    var json = JsonSerializer.Serialize(todo);
                    var options = new DistributedCacheEntryOptions { AbsoluteExpirationRelativeToNow = _cacheDuration };
                    await _cache.SetStringAsync(cacheKey, json, options);
                }
                else
                {
                    _logger.LogDebug("Cache hit for key {Key}", cacheKey);
                    todo = JsonSerializer.Deserialize<Todo>(cached);
                }

                _logger.LogInformation("Returning todo {Id}", id);
                return Ok(todo);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting todo by id {Id}", id);
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateTodo([FromRoute] int id, [FromBody] TodoDto request)
        {
            try
            {
                var existingTodo = await _todoService.GetTodoByIdAsync(id);
                if (existingTodo == null)
                {
                    return NotFound();
                }

                var todo = new Todo
                {
                    Id = id,
                    Title = request.Title,
                    Description = request.Description,
                    IsCompleted = request.IsCompleted
                };

                var result = await _todoService.UpdateTodoAsync(id, todo);
                // Bump stamp to invalidate cache keys
                await _stampService.BumpStampAsync();
                _logger.LogInformation("Updated todo {Id}", id);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating todo {Id}", id);
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodo([FromRoute] int id)
        {
            try
            {
                var result = await _todoService.DeleteTodoAsync(id);
                if (result)
                {
                    // Bump stamp to invalidate cache keys
                    await _stampService.BumpStampAsync();
                    _logger.LogInformation("Deleted todo {Id}", id);
                    return Ok(new { message = "Todo deleted successfully" });
                }
                return NotFound();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting todo {Id}", id);
                return BadRequest(ex.Message);
            }
        }
    }
}
