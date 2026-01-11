using TodoApi.DTOs;
using TodoApi.Validators;

namespace TodoApi.Tests.Validators;

public class CreateTodoRequestValidatorTests
{
    private readonly CreateTodoRequestValidator _validator;

    public CreateTodoRequestValidatorTests()
    {
        _validator = new CreateTodoRequestValidator();
    }

    [Fact]
    public void Validate_GivenValidRequest_WhenValidated_ThenReturnsValid()
    {
        var request = new CreateTodoRequest
        {
            Title = "Valid Title",
            Description = "Valid Description",
            IsCompleted = false
        };

        var result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_GivenEmptyTitle_WhenValidated_ThenReturnsInvalid()
    {
        var request = new CreateTodoRequest
        {
            Title = string.Empty,
            Description = "Description"
        };

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
        Assert.Contains(result.Errors, e => e.PropertyName == "Title");
    }

    [Fact]
    public void Validate_GivenNullTitle_WhenValidated_ThenReturnsInvalid()
    {
        var request = new CreateTodoRequest
        {
            Title = null!,
            Description = "Description"
        };

        var result = _validator.Validate(request);

        Assert.False(result.IsValid);
    }

    [Fact]
    public void Validate_GivenNullDescription_WhenValidated_ThenReturnsValid()
    {
        var request = new CreateTodoRequest
        {
            Title = "Valid Title",
            Description = null
        };

        var result = _validator.Validate(request);

        Assert.True(result.IsValid);
    }
}