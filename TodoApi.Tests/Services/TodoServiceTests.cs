using Microsoft.Extensions.Logging;
using Moq;
using TodoApi.Dtos;
using TodoApi.Exceptions;
using TodoApi.Models;
using TodoApi.Repositories;
using TodoApi.Services;
using Xunit;

namespace TodoApi.Tests.Services
{
    /// <summary>
    /// Unit tests for TodoService business logic, isolated from persistence via a
    /// mocked ITodoRepository. Each test uses its own repository mock, so there is
    /// no shared state between tests (unlike the original tests, which all hit the
    /// same on-disk SQLite database).
    /// </summary>
    public class TodoServiceTests
    {
        private static TodoService CreateService(Mock<ITodoRepository> repositoryMock)
        {
            return new TodoService(repositoryMock.Object, Mock.Of<ILogger<TodoService>>());
        }

        [Fact]
        public async Task CreateTodoAsync_ValidRequest_ReturnsCreatedTodoWithServerAssignedFields()
        {
            var repositoryMock = new Mock<ITodoRepository>();
            repositoryMock
                .Setup(r => r.AddAsync(It.IsAny<Todo>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Todo t, CancellationToken _) =>
                {
                    t.Id = 42;
                    return t;
                });

            var service = CreateService(repositoryMock);
            var request = new CreateTodoRequest { Title = "Buy milk", Description = "2%", IsCompleted = false };

            var result = await service.CreateTodoAsync(request);

            Assert.Equal(42, result.Id);
            Assert.Equal("Buy milk", result.Title);
            Assert.False(result.IsCompleted);
            Assert.True(result.CreatedAt > DateTime.MinValue);
            repositoryMock.Verify(r => r.AddAsync(It.IsAny<Todo>(), It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task CreateTodoAsync_TrimsWhitespaceFromTitleAndDescription()
        {
            var repositoryMock = new Mock<ITodoRepository>();
            Todo? captured = null;
            repositoryMock
                .Setup(r => r.AddAsync(It.IsAny<Todo>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Todo t, CancellationToken _) => { captured = t; t.Id = 1; return t; });

            var service = CreateService(repositoryMock);
            await service.CreateTodoAsync(new CreateTodoRequest { Title = "  Buy milk  ", Description = "  2%  " });

            Assert.Equal("Buy milk", captured!.Title);
            Assert.Equal("2%", captured.Description);
        }

        [Fact]
        public async Task GetAllTodosAsync_ReturnsAllItemsMappedToResponses()
        {
            var repositoryMock = new Mock<ITodoRepository>();
            repositoryMock
                .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Todo>
                {
                    new() { Id = 1, Title = "A", CreatedAt = DateTime.UtcNow },
                    new() { Id = 2, Title = "B", CreatedAt = DateTime.UtcNow }
                });

            var service = CreateService(repositoryMock);
            var result = await service.GetAllTodosAsync();

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetAllTodosAsync_NoItems_ReturnsEmptyList()
        {
            var repositoryMock = new Mock<ITodoRepository>();
            repositoryMock
                .Setup(r => r.GetAllAsync(It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Todo>());

            var service = CreateService(repositoryMock);
            var result = await service.GetAllTodosAsync();

            Assert.Empty(result);
        }

        [Fact]
        public async Task GetTodoByIdAsync_ExistingId_ReturnsTodo()
        {
            var repositoryMock = new Mock<ITodoRepository>();
            repositoryMock
                .Setup(r => r.GetByIdAsync(5, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Todo { Id = 5, Title = "Found", CreatedAt = DateTime.UtcNow });

            var service = CreateService(repositoryMock);
            var result = await service.GetTodoByIdAsync(5);

            Assert.Equal(5, result.Id);
            Assert.Equal("Found", result.Title);
        }

        [Fact]
        public async Task GetTodoByIdAsync_MissingId_ThrowsTodoNotFoundException()
        {
            var repositoryMock = new Mock<ITodoRepository>();
            repositoryMock
                .Setup(r => r.GetByIdAsync(999, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Todo?)null);

            var service = CreateService(repositoryMock);

            await Assert.ThrowsAsync<TodoNotFoundException>(() => service.GetTodoByIdAsync(999));
        }

        [Fact]
        public async Task UpdateTodoAsync_ExistingId_UpdatesAndReturnsTodo()
        {
            var repositoryMock = new Mock<ITodoRepository>();
            repositoryMock
                .Setup(r => r.UpdateAsync(It.IsAny<Todo>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);
            repositoryMock
                .Setup(r => r.GetByIdAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(new Todo { Id = 1, Title = "Updated", IsCompleted = true, CreatedAt = DateTime.UtcNow });

            var service = CreateService(repositoryMock);
            var result = await service.UpdateTodoAsync(1, new UpdateTodoRequest { Title = "Updated", IsCompleted = true });

            Assert.Equal("Updated", result.Title);
            Assert.True(result.IsCompleted);
        }

        [Fact]
        public async Task UpdateTodoAsync_MissingId_ThrowsTodoNotFoundException()
        {
            var repositoryMock = new Mock<ITodoRepository>();
            repositoryMock
                .Setup(r => r.UpdateAsync(It.IsAny<Todo>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var service = CreateService(repositoryMock);

            await Assert.ThrowsAsync<TodoNotFoundException>(
                () => service.UpdateTodoAsync(999, new UpdateTodoRequest { Title = "X" }));
        }

        [Fact]
        public async Task DeleteTodoAsync_ExistingId_CompletesSuccessfully()
        {
            var repositoryMock = new Mock<ITodoRepository>();
            repositoryMock
                .Setup(r => r.DeleteAsync(1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(true);

            var service = CreateService(repositoryMock);

            await service.DeleteTodoAsync(1);

            repositoryMock.Verify(r => r.DeleteAsync(1, It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task DeleteTodoAsync_MissingId_ThrowsTodoNotFoundException()
        {
            var repositoryMock = new Mock<ITodoRepository>();
            repositoryMock
                .Setup(r => r.DeleteAsync(999, It.IsAny<CancellationToken>()))
                .ReturnsAsync(false);

            var service = CreateService(repositoryMock);

            await Assert.ThrowsAsync<TodoNotFoundException>(() => service.DeleteTodoAsync(999));
        }
    }
}
