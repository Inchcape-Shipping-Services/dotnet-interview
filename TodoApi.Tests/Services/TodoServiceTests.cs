using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;
using TodoApi.Services;
using Xunit;

namespace TodoApi.Tests.Services
{
    public class TodoServiceTests
    {
        private TodoDbContext CreateContext(string name)
        {
            var options = new DbContextOptionsBuilder<TodoDbContext>()
                .UseInMemoryDatabase(databaseName: name)
                .Options;

            return new TodoDbContext(options);
        }

        private TodoService CreateService(TodoDbContext context) => new TodoService(context);

        [Fact]
        public async Task CreateTodo_Should_Persist_And_ReturnWithId()
        {
            await using var context = CreateContext("Svc_CreateTodo");
            var service = CreateService(context);

            var todo = new Todo { Title = "Test", Description = "Desc" };
            var result = await service.CreateTodoAsync(todo);

            Assert.NotNull(result);
            Assert.True(result.Id > 0);
        }

        [Fact]
        public async Task GetAllTodos_Should_ReturnInsertedItems()
        {
            await using var context = CreateContext("Svc_GetAll");
            var service = CreateService(context);

            await service.CreateTodoAsync(new Todo { Title = "A", Description = "1" });
            await service.CreateTodoAsync(new Todo { Title = "B", Description = "2" });

            var all = await service.GetAllTodosAsync();
            Assert.Equal(2, all.Count);
        }

        [Fact]
        public async Task UpdateTodo_Should_ModifyExisting()
        {
            await using var context = CreateContext("Svc_Update");
            var service = CreateService(context);

            var created = await service.CreateTodoAsync(new Todo { Title = "Old", Description = "D" });

            var update = new Todo { Title = "New", Description = "NewD", IsCompleted = true };
            var updated = await service.UpdateTodoAsync(created.Id, update);

            Assert.Equal("New", updated.Title);
            Assert.True(updated.IsCompleted);
        }

        [Fact]
        public async Task DeleteTodo_Should_RemoveItem()
        {
            await using var context = CreateContext("Svc_Delete");
            var service = CreateService(context);

            var created = await service.CreateTodoAsync(new Todo { Title = "T", Description = "D" });
            var deleted = await service.DeleteTodoAsync(created.Id);

            Assert.True(deleted);
            var found = await service.GetTodoByIdAsync(created.Id);
            Assert.Null(found);
        }
    }
}
