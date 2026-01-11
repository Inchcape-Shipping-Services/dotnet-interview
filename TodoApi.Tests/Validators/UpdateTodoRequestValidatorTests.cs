using TodoApi.DTOs;
using TodoApi.Validators;

namespace TodoApi.Tests.Validators;

public class UpdateTodoRequestValidatorTests
{
    private readonly UpdateTodoRequestValidator _validator;

    public UpdateTodoRequestValidatorTests()
    {
        _validator = new UpdateTodoRequestValidator();
    }

    [Fact]
    public void Validate_GivenValidRequest_WhenValidated_ThenReturnsValid()
    {
        var request = new UpdateTodoRequest
        {
            Id = 1,
            Title = "Valid Title",
            Description = "Valid Description",
            IsCompleted = true
        };

        var result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_GivenZeroId_WhenValidated_ThenReturnsInvalid()
    {
        var request = new UpdateTodoRequest
        {
            Id = 0,
            Title = "Valid Title"
        };

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Id");
    }

    [Fact]
    public void Validate_GivenNegativeId_WhenValidated_ThenReturnsInvalid()
    {
        var request = new UpdateTodoRequest
        {
            Id = -1,
            Title = "Valid Title"
        };

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_GivenEmptyTitle_WhenValidated_ThenReturnsInvalid()
    {
        var request = new UpdateTodoRequest
        {
            Id = 1,
            Title = string.Empty
        };

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Title");
    }
}