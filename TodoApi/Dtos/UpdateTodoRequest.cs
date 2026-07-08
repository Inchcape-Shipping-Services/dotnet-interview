using System.ComponentModel.DataAnnotations;

namespace TodoApi.Dtos
{
    /// <summary>
    /// Payload for updating an existing TODO item. The id comes from the route,
    /// not the body, so there is no ambiguity/mismatch between the two.
    /// </summary>
    public class UpdateTodoRequest
    {
        [Required(AllowEmptyStrings = false)]
        [StringLength(200, MinimumLength = 1)]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Description { get; set; }

        public bool IsCompleted { get; set; }
    }
}
