using System.ComponentModel.DataAnnotations;

namespace TodoApi.Dtos
{
    public class CreateTodoRequestDto
    {

        [Required]
        [MaxLength(100)]
        public string Title { get; set; }

        [MaxLength(500)]
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
