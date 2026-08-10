using System.ComponentModel.DataAnnotations;

namespace TodoApi.Models
{
    public class TodoDto
    {
        [Required]
        public string Title { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public bool IsCompleted { get; set; } = false;
    }
}
