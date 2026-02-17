using System.ComponentModel.DataAnnotations;

namespace TodoApp.Blazor.Models
{
    public sealed class UpdateTodoItemDto
    {
        [Required,MinLength(1,ErrorMessage ="Tytul nie moze byc pusty"),MaxLength(255,ErrorMessage ="Tytul moze miec max 255 znakow")]
        public string Title { get; set; }
        [MaxLength(1000,ErrorMessage ="Opis moze miec max 1000 znakow")]
        public string Description { get; set; }
        public bool IsDone { get; set; }
    }
}
