using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using TodoApi.Controllers;
using TodoApi.Data;
using TodoApi.Models;
using Xunit;

namespace TodoApi.Tests.Controllers;

public class TodosControllerTests
{
    [Fact]
    public async Task GetAll_ReturnsOkWithItems()
    {
        var mockRepo = new Mock<ITodoRepository>();
        mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<TodoItem>
        {
            new TodoItem { Id = 1, Title = "A", CreatedAt = System.DateTime.UtcNow }
        });

        var controller = new TodosController(mockRepo.Object, NullLogger<TodosController>.Instance);

        var result = await controller.GetAll();
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var items = Assert.IsAssignableFrom<IEnumerable<TodoItem>>(ok.Value);
        Assert.Single(items);
    }

    [Fact]
    public async Task GetById_NotFound_WhenMissing()
    {
        var mockRepo = new Mock<ITodoRepository>();
        mockRepo.Setup(r => r.GetByIdAsync(It.IsAny<int>())).ReturnsAsync((TodoItem?)null);

        var controller = new TodosController(mockRepo.Object, NullLogger<TodosController>.Instance);

        var result = await controller.GetById(123);
        Assert.IsType<NotFoundResult>(result.Result);
    }
}