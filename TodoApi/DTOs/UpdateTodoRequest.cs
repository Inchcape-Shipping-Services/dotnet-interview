namespace TodoApi.DTOs
{
    public class UpdateTodoRequest
    {
        // Notice we don't need 'Id' here if we pass it in the URL path (api/todo/1)
        public string Title { get; set; }
        public string Description { get; set; }
        public bool IsCompleted { get; set; }
    }
}