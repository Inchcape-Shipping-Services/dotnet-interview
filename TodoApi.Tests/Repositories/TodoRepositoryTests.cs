using Microsoft.EntityFrameworkCore;
using TodoApi.Data;
using TodoApi.Models;
using TodoApi.Repositories;
using Xunit;

namespace TodoApi.Tests.Repositories
{
    /// <summary>
    /// Exercises TodoRepository against a real (in-memory) EF Core provider, so
    /// these tests catch mapping/query issues that a mocked repository never would.
    /// Every test gets its own uniquely-named in-memory database, so tests are
    /// isolated and can run in parallel safely.
    /// </summary>
    public class TodoRepositoryTests
    {
        private static TodoDbContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<TodoDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new TodoDbContext(options);
        }

        [Fact]
        public async Task AddAsync_PersistsTodoAndAssignsId()
        {
            using var context = CreateContext();
            var repository = new TodoRepository(context);

            var created = await repository.AddAsync(new Todo { Title = "Task", CreatedAt = DateTime.UtcNow });

            Assert.True(created.Id > 0);
            Assert.Equal(1, await context.Todos.CountAsync());
        }

        [Fact]
        public async Task GetAllAsync_ReturnsAllPersistedTodos()
        {
            using var context = CreateContext();
            var repository = new TodoRepository(context);
            await repository.AddAsync(new Todo { Title = "A", CreatedAt = DateTime.UtcNow });
            await repository.AddAsync(new Todo { Title = "B", CreatedAt = DateTime.UtcNow });

            var all = await repository.GetAllAsync();

            Assert.Equal(2, all.Count);
        }

        [Fact]
        public async Task GetAllAsync_EmptyDatabase_ReturnsEmptyList()
        {
            using var context = CreateContext();
            var repository = new TodoRepository(context);

            var all = await repository.GetAllAsync();

            Assert.Empty(all);
        }

        [Fact]
        public async Task GetByIdAsync_ExistingId_ReturnsTodo()
        {
            using var context = CreateContext();
            var repository = new TodoRepository(context);
            var created = await repository.AddAsync(new Todo { Title = "Findme", CreatedAt = DateTime.UtcNow });

            var found = await repository.GetByIdAsync(created.Id);

            Assert.NotNull(found);
            Assert.Equal("Findme", found!.Title);
        }

        [Fact]
        public async Task GetByIdAsync_MissingId_ReturnsNull()
        {
            using var context = CreateContext();
            var repository = new TodoRepository(context);

            var found = await repository.GetByIdAsync(12345);

            Assert.Null(found);
        }

        [Fact]
        public async Task UpdateAsync_ExistingId_UpdatesFieldsAndReturnsTrue()
        {
            using var context = CreateContext();
            var repository = new TodoRepository(context);
            var created = await repository.AddAsync(new Todo { Title = "Old", CreatedAt = DateTime.UtcNow });

            var updated = await repository.UpdateAsync(new Todo { Id = created.Id, Title = "New", IsCompleted = true });

            Assert.True(updated);
            var reloaded = await repository.GetByIdAsync(created.Id);
            Assert.Equal("New", reloaded!.Title);
            Assert.True(reloaded.IsCompleted);
        }

        [Fact]
        public async Task UpdateAsync_MissingId_ReturnsFalse()
        {
            using var context = CreateContext();
            var repository = new TodoRepository(context);

            var updated = await repository.UpdateAsync(new Todo { Id = 999, Title = "X" });

            Assert.False(updated);
        }

        [Fact]
        public async Task DeleteAsync_ExistingId_RemovesTodoAndReturnsTrue()
        {
            using var context = CreateContext();
            var repository = new TodoRepository(context);
            var created = await repository.AddAsync(new Todo { Title = "Bye", CreatedAt = DateTime.UtcNow });

            var deleted = await repository.DeleteAsync(created.Id);

            Assert.True(deleted);
            Assert.Null(await repository.GetByIdAsync(created.Id));
        }

        [Fact]
        public async Task DeleteAsync_MissingId_ReturnsFalse()
        {
            using var context = CreateContext();
            var repository = new TodoRepository(context);

            var deleted = await repository.DeleteAsync(999);

            Assert.False(deleted);
        }
    }
}
