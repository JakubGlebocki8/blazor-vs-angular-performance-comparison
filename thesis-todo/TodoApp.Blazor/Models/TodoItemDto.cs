using System.ComponentModel.DataAnnotations;

namespace TodoApp.Blazor.Models
{
    public sealed class TodoItemDto
    {
        public int Id { get; set; }
        [Required]
        public string Title { get; set; }
        public string? Description { get; set; }
        public bool IsDone
        {
            get; set;
        }
    }
}