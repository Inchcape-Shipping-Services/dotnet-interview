using System.ComponentModel.DataAnnotations;
namespace TodoApi.DTOs;

public class UpdateTodoDto
{
    [Required]
    [MaxLength(200)]
    public string? Title { get; set; }

    public string? Description { get; set; }

    public bool IsCompleted { get; set; }
}