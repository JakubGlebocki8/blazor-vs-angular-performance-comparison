using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TodoApp.Application.DTOs
{
    public class UpdateTodoItemDTO
    {
        [Required, MinLength(1), MaxLength(200)]
        public string Title { get; set; } = string.Empty;
        public string? Description {  get; set; }
        public bool IsDone { get; set; }
    }
}
