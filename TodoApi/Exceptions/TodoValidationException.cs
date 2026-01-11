namespace TodoApi.Exceptions;

public class TodoValidationException : Exception
{
    public TodoValidationException(string message) : base(message)
    {
    }

    public TodoValidationException(string message, Exception innerException) : base(message, innerException)
    {
    }
}