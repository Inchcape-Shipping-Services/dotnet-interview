using FluentValidation;
using FluentValidation.Results;

namespace TodoApi.Services;

public class ValidationService(IServiceProvider serviceProvider) : IValidationService
{
    public ValidationResult Validate<T>(T instance)
    {
        var validator = serviceProvider.GetService<IValidator<T>>();
        if (validator == null)
        {
            return new ValidationResult();
        }

        return validator.Validate(instance);
    }
}