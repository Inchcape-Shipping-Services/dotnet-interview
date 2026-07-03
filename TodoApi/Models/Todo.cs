namespace TodoApi.Models
{
    public class Todo
    {
        [key]
        public int Id { get; set; }
        [maxlength(600)]
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
