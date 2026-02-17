using TodoApp.api.Domain.Models;

namespace TodoApp.Application.Interfaces
{
    public interface ITodoRepository
    {
        Task<List<TodoItem>> GetAllAsync(CancellationToken ct = default);
        Task<TodoItem?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<TodoItem> AddAsync(TodoItem item, CancellationToken ct = default);
        Task UpdateAsync(TodoItem item, CancellationToken ct = default);
        Task DeleteAsync(TodoItem item, CancellationToken ct = default);
    }
}
