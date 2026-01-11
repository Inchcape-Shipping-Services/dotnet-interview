using TodoApi.DTOs;
using TodoApi.Mappers;
using TodoApi.Models;

namespace TodoApi.Tests.Mappers;

public class TodoMapperTests
{
    private readonly TodoMapper _mapper;

    public TodoMapperTests()
    {
        _mapper = new TodoMapper();
    }

    [Fact]
    public void ToDomain_GivenCreateTodoRequest_WhenMapped_ThenReturnsTodoWithCorrectProperties()
    {
        var request = new CreateTodoRequest
        {
            Title = "Test Todo",
            Description = "Test Description",
            IsCompleted = true
        };

        var result = _mapper.ToDomain(request);

        Assert.NotNull(result);
        Assert.Equal("Test Todo", result.Title);
        Assert.Equal("Test Description", result.Description);
        Assert.True(result.IsCompleted);
        Assert.Equal(0, result.Id);
    }

    [Fact]
    public void ToDomain_GivenCreateTodoRequestWithNullDescription_WhenMapped_ThenReturnsTodoWithNullDescription()
    {
        var request = new CreateTodoRequest
        {
            Title = "Test Todo",
            Description = null,
            IsCompleted = false
        };

        var result = _mapper.ToDomain(request);

        Assert.Null(result.Description);
    }

    [Fact]
    public void ToResponse_GivenTodo_WhenMapped_ThenReturnsTodoResponseWithCorrectProperties()
    {
        var todo = new Todo
        {
            Id = 1,
            Title = "Test Todo",
            Description = "Test Description",
            IsCompleted = true,
            CreatedAt = DateTime.UtcNow
        };

        var result = _mapper.ToResponse(todo);

        Assert.NotNull(result);
        Assert.Equal(1, result.Id);
        Assert.Equal("Test Todo", result.Title);
        Assert.Equal("Test Description", result.Description);
        Assert.True(result.IsCompleted);
        Assert.Equal(todo.CreatedAt, result.CreatedAt);
    }

    [Fact]
    public void ToDomain_GivenUpdateTodoRequest_WhenMapped_ThenReturnsTodoWithCorrectProperties()
    {
        var request = new UpdateTodoRequest
        {
            Id = 1,
            Title = "Updated Todo",
            Description = "Updated Description",
            IsCompleted = true
        };

        var result = _mapper.ToDomain(request);

        Assert.NotNull(result);
        Assert.Equal("Updated Todo", result.Title);
        Assert.Equal("Updated Description", result.Description);
        Assert.True(result.IsCompleted);
    }

    [Fact]
    public void ToResponseList_GivenListOfTodos_WhenMapped_ThenReturnsListOfTodoResponses()
    {
        var todos = new List<Todo>
        {
            new() { Id = 1, Title = "Todo 1", IsCompleted = false, CreatedAt = DateTime.UtcNow },
            new() { Id = 2, Title = "Todo 2", IsCompleted = true, CreatedAt = DateTime.UtcNow }
        };

        var result = _mapper.ToResponseList(todos);

        Assert.NotNull(result);
        Assert.Equal(2, result.Count);
        Assert.Equal(1, result[0].Id);
        Assert.Equal(2, result[1].Id);
    }
}