using System.ComponentModel.DataAnnotations;

namespace TodoApi.Dtos
{
    /// <summary>
    /// Payload for creating a new TODO item. Deliberately excludes Id/CreatedAt -
    /// those are server-assigned and must never be settable by the client.
    /// </summary>
    public class CreateTodoRequest
    {
        [Required(AllowEmptyStrings = false)]
        [StringLength(200, MinimumLength = 1)]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Description { get; set; }

        public bool IsCompleted { get; set; }
    }
}
