using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;
using Moq;
using TodoApi.Controllers;
using TodoApi.Models;
using TodoApi.Services;
using Xunit;

namespace TodoApi.Tests.Controllers
{
    public class TodoControllerTests
    {
        [Fact]
        public async Task CreateTodo_ReturnsOk()
        {
            // Arrange
            var mockCache = new Mock<IDistributedCache>();
            var mockStamp = new Mock<IStampService>();
            var mockKey = new Mock<ICacheKeyProvider>();

            mockKey.Setup(k => k.GetListKeyAsync()).ReturnsAsync("k1");
            mockStamp.Setup(s => s.BumpStampAsync()).Returns(Task.CompletedTask);

            var inMemorySettings = new Dictionary<string, string?> { { "Caching:TodoCacheDurationSeconds", "30" } };
            IConfiguration configuration = new ConfigurationBuilder().AddInMemoryCollection(inMemorySettings).Build();

            // Mock ITodoService
            var mockService = new Mock<ITodoService>();
            mockService.Setup(s => s.CreateTodoAsync(It.IsAny<Todo>())).ReturnsAsync((Todo t) =>
            {
                t.Id = 1;
                t.CreatedAt = System.DateTime.UtcNow;
                return t;
            });

            var controller = new TodoController(mockService.Object, mockCache.Object, configuration, mockKey.Object, mockStamp.Object);

            var dto = new TodoDto { Title = "T", Description = "D" };

            // Act
            var result = await controller.CreateTodo(dto);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            var returned = Assert.IsType<Todo>(ok.Value);
            Assert.Equal(1, returned.Id);

            mockService.Verify(s => s.CreateTodoAsync(It.IsAny<Todo>()), Times.Once);
            mockStamp.Verify(s => s.BumpStampAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAll_ReturnsList_FromService_WhenCacheMiss()
        {
            // Arrange
            var mockService = new Mock<ITodoService>();
            var mockCache = new Mock<IDistributedCache>();
            var mockStamp = new Mock<IStampService>();
            var mockKey = new Mock<ICacheKeyProvider>();

            var list = new List<Todo> { new Todo { Id = 1, Title = "A" } };
            mockService.Setup(s => s.GetAllTodosAsync()).ReturnsAsync(list);
            mockKey.Setup(k => k.GetListKeyAsync()).ReturnsAsync("k1");
            mockCache.Setup(c => c.GetStringAsync("k1", default)).ReturnsAsync((string?)null);
            mockCache.Setup(c => c.SetStringAsync("k1", It.IsAny<string>(), It.IsAny<DistributedCacheEntryOptions>(), default)).Returns(Task.CompletedTask);

            var configuration = new ConfigurationBuilder().Build();
            var controller = new TodoController(mockService.Object, mockCache.Object, configuration, mockKey.Object, mockStamp.Object);

            // Act
            var result = await controller.GetAll();

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            var returned = Assert.IsType<List<Todo>>(ok.Value);
            Assert.Single(returned);
            mockService.Verify(s => s.GetAllTodosAsync(), Times.Once);
            mockCache.Verify(c => c.SetStringAsync("k1", It.IsAny<string>(), It.IsAny<DistributedCacheEntryOptions>(), default), Times.Once);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenMissing()
        {
            var mockService = new Mock<ITodoService>();
            var mockCache = new Mock<IDistributedCache>();
            var mockStamp = new Mock<IStampService>();
            var mockKey = new Mock<ICacheKeyProvider>();

            mockKey.Setup(k => k.GetItemKeyAsync(5)).ReturnsAsync("k5");
            mockCache.Setup(c => c.GetStringAsync("k5", default)).ReturnsAsync((string?)null);
            mockService.Setup(s => s.GetTodoByIdAsync(5)).ReturnsAsync((Todo?)null);

            var configuration = new ConfigurationBuilder().Build();
            var controller = new TodoController(mockService.Object, mockCache.Object, configuration, mockKey.Object, mockStamp.Object);

            var result = await controller.GetById(5);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task UpdateTodo_BumpsStamp_OnSuccess()
        {
            var mockService = new Mock<ITodoService>();
            var mockCache = new Mock<IDistributedCache>();
            var mockStamp = new Mock<IStampService>();
            var mockKey = new Mock<ICacheKeyProvider>();

            mockService.Setup(s => s.GetTodoByIdAsync(1)).ReturnsAsync(new Todo { Id = 1, Title = "X" });
            mockService.Setup(s => s.UpdateTodoAsync(1, It.IsAny<Todo>())).ReturnsAsync((int id, Todo t) => t);

            var configuration = new ConfigurationBuilder().Build();
            var controller = new TodoController(mockService.Object, mockCache.Object, configuration, mockKey.Object, mockStamp.Object);

            var dto = new TodoDto { Title = "New", Description = "D", IsCompleted = true };
            var result = await controller.UpdateTodo(1, dto);

            Assert.IsType<OkObjectResult>(result);
            mockStamp.Verify(s => s.BumpStampAsync(), Times.Once);
        }

        [Fact]
        public async Task DeleteTodo_BumpsStamp_OnSuccess()
        {
            var mockService = new Mock<ITodoService>();
            var mockCache = new Mock<IDistributedCache>();
            var mockStamp = new Mock<IStampService>();
            var mockKey = new Mock<ICacheKeyProvider>();

            mockService.Setup(s => s.DeleteTodoAsync(2)).ReturnsAsync(true);

            var configuration = new ConfigurationBuilder().Build();
            var controller = new TodoController(mockService.Object, mockCache.Object, configuration, mockKey.Object, mockStamp.Object);

            var result = await controller.DeleteTodo(2);

            Assert.IsType<OkObjectResult>(result);
            mockStamp.Verify(s => s.BumpStampAsync(), Times.Once);
        }
    }
}
