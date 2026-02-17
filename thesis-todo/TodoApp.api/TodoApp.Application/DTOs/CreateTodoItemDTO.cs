using System.ComponentModel.DataAnnotations;

namespace TodoApp.api.DTOs
{
    public class CreateTodoItemDTO
    {
        [Required,MinLength(1),MaxLength(200)]
        public string Title {  get; set; }
        [MaxLength(1000)]
        public string Description { get; set; }
    }
}
