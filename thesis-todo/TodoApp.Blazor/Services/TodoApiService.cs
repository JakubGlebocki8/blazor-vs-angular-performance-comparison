using System.Net.Http.Json;
using System.Text.Json;
using TodoApp.Blazor.Models;

namespace TodoApp.Blazor.Services
{
    public sealed class TodoApiService
    {
        private readonly HttpClient _http;
        public TodoApiService(HttpClient http)
        {
            _http = http;
        }
        public async Task<IReadOnlyList<TodoItemDto>> GetAllAsync(CancellationToken ct = default) => await _http.GetFromJsonAsync<IReadOnlyList<TodoItemDto>>("api/todos", ct) ?? Array.Empty<TodoItemDto>();  

        public async Task ToggleAsync (int id,CancellationToken ct = default)
        {
            var res = await _http.PatchAsync($"api/todos/{id}/toggle", content: null, ct);
            res.EnsureSuccessStatusCode();
        }
        public async Task<TodoItemDto> CreateAsync (CreateTodoItemDto dto,CancellationToken ct = default)
        {
            var res = await _http.PostAsJsonAsync("api/todos",dto, ct);
            res.EnsureSuccessStatusCode ();
            return (await res.Content.ReadFromJsonAsync<TodoItemDto>(cancellationToken: ct))!;
        }
        public async Task DeleteAsync(int id, CancellationToken ct = default)
        {
            var res = await _http.DeleteAsync($"api/todos/{id}", ct);
            res.EnsureSuccessStatusCode();
        }
        public async Task UpdateAsync (int id,UpdateTodoItemDto dto,CancellationToken ct = default)
        {
            var res = await _http.PutAsJsonAsync($"api/todos/{id}",dto, ct);
            res.EnsureSuccessStatusCode() ;
        }
    }
}
