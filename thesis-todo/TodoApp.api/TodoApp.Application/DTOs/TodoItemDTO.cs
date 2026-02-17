namespace TodoApp.api.DTOs
{
    public class TodoItemDTO
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public bool IsDone { get; set; }
    }
}
