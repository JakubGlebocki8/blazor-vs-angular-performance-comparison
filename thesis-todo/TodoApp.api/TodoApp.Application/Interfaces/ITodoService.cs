using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoApp.api.DTOs;
using TodoApp.api.Domain.Models;
using TodoApp.Application.DTOs;
namespace TodoApp.Application.Interfaces
{
    public interface ITodoService 
    {
        Task<IReadOnlyList<TodoItemDTO>> GetAllAsync(CancellationToken ct = default);
        Task<TodoItemDTO?> GetByIdAsync(int id,CancellationToken ct = default);
        Task<TodoItemDTO> CreateTodoAsync(CreateTodoItemDTO createTodoItem, CancellationToken ct = default);
        Task<bool> UpdateAsync(int id,UpdateTodoItemDTO todoItemDTO,CancellationToken ct = default);
        Task<bool> ToggleDoneAsync (int id,CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    }
}
