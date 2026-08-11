namespace TodoApi.Exceptions;

public class TodoNotFoundException : Exception
{
    public TodoNotFoundException(int id)
        : base($"Todo item with id {id} was not found.")
    {
    }
}