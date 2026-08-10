namespace TodoApi.Models
{
    public class CacheSettings
    {
        public string Prefix { get; set; } = "todoapi";
        public string TodoListKey { get; set; } = "todos";
        public string TodoItemKeyFormat { get; set; } = "todo_{0}";
        public string StampKey { get; set; } = "cache:stamp:todos";
        public int TodoCacheDurationSeconds { get; set; } = 300;
    }
}
