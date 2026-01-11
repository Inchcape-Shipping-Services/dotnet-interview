namespace TodoApi.Exceptions;

public class TodoNotFoundException(int id) : Exception($"Todo with id {id} was not found")
{
    public int Id { get; } = id;
}