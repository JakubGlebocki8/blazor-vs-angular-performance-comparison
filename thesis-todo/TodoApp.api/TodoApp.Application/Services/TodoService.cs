using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoApp.api.Domain.Models;
using TodoApp.api.DTOs;
using TodoApp.Application.DTOs;
using TodoApp.Application.Interfaces;

namespace TodoApp.Application.Services
{
    public class TodoService : ITodoService
    {
        private readonly IMapper _mapper;
        private readonly ITodoRepository _repo;
        public TodoService(ITodoRepository repo, IMapper mapper)
        {
            _repo = repo;
            _mapper = mapper;
        }
        public async Task<TodoItemDTO> CreateTodoAsync(CreateTodoItemDTO createTodoItem, CancellationToken ct = default)
        {
            var entity = _mapper.Map<TodoItem>(createTodoItem);
            entity.Title = entity.Title.Trim();
            var created = await _repo.AddAsync(entity, ct);
            return _mapper.Map<TodoItemDTO>(created);
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
        {
            var existing = await _repo.GetByIdAsync(id,ct);
            if(existing is null) return false;

            await _repo.DeleteAsync(existing, ct);
            return true;
        }

        public async Task<IReadOnlyList<TodoItemDTO>> GetAllAsync(CancellationToken ct = default)
        {
            var items = await _repo.GetAllAsync(ct);
            return _mapper.Map<IReadOnlyList<TodoItemDTO>>(items);
        }

        public async Task<TodoItemDTO?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            var item = await _repo.GetByIdAsync(id,ct);
            return item  is null ? null : _mapper.Map<TodoItemDTO>(item);
        }

        public async Task<bool> ToggleDoneAsync(int id, CancellationToken ct = default)
        {
            var existing = await _repo.GetByIdAsync(id, ct);
            if (existing is null) return false;

            existing.IsDone = !existing.IsDone;
            await _repo.UpdateAsync(existing, ct);
            return true;
        }

        public async Task<bool> UpdateAsync(int id, UpdateTodoItemDTO todoItemDTO, CancellationToken ct = default)
        {
            var existing = await _repo.GetByIdAsync(id, ct);
            if (existing is null) return false;
            existing.Title = (todoItemDTO.Title ?? "").Trim();
            existing.Description = todoItemDTO.Description;
            existing.IsDone = todoItemDTO.IsDone;
            await _repo.UpdateAsync(existing, ct);
            return true;
        }
    }
}
