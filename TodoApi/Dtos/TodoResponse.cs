namespace TodoApi.Dtos
{
    /// <summary>
    /// Shape returned to API consumers. Kept separate from the Todo entity so the
    /// persistence model can evolve without breaking the public contract.
    /// </summary>
    public class TodoResponse
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
