using FluentValidation;
using TodoApi.DTOs;

namespace TodoApi.Validators;

public class GetTodoRequestValidator : AbstractValidator<GetTodoRequest>
{
    public GetTodoRequestValidator()
    {
        RuleFor(x => x.Id)
            .GreaterThan(0).WithMessage("Id must be greater than 0")
            .When(x => x.Id.HasValue);
    }
}