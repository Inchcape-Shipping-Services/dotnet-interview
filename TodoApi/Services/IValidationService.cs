using FluentValidation.Results;

namespace TodoApi.Services;

public interface IValidationService
{
    ValidationResult Validate<T>(T instance);
}