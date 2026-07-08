namespace TodoApi.Models
{
    /// <summary>
    /// Database entity representing a TODO item. This type is persisted via EF Core
    /// and is intentionally not exposed directly on the API surface - see TodoApi.Dtos
    /// for the request/response contracts.
    /// </summary>
    public class Todo
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsCompleted { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}
