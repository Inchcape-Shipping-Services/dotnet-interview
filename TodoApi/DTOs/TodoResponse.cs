namespace TodoApi.DTOs;

public class TodoResponse
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public bool IsCompleted { get; set; }
}