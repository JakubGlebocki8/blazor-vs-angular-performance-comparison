using System.ComponentModel.DataAnnotations;

namespace TodoApp.Blazor.Models
{
    public sealed class  CreateTodoItemDto
    {
        [Required(ErrorMessage = "Tytul jest wymagany.")]
        [MinLength(1,ErrorMessage ="Tytul nie moze byc pusty.")]
        [MaxLength(200,ErrorMessage ="Tytul moze miec max 200 znakow.")]
        public string Title { get; set; }
        [MaxLength(1000,ErrorMessage ="Opis moze miec max 1000 znakow")]
        public string Description { get; set; }
    }
}
