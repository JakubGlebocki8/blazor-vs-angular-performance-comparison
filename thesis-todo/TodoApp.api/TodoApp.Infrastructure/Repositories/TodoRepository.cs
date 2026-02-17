using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TodoApp.api.Domain.Models;
using TodoApp.api.DTOs;
using TodoApp.Application.Interfaces;
using TodoApp.Infrastructure.Data;


namespace TodoApp.Infrastructure.Repositories
{

    public class TodoRepository : ITodoRepository
    {
        private readonly AppDbContext _dbContext;
        public TodoRepository(AppDbContext dbContext)
        {
            _dbContext = dbContext ?? throw new ArgumentNullException(nameof(dbContext));
        }

        public async Task<TodoItem> AddAsync(TodoItem item, CancellationToken ct = default)
        {
            if (item is null) throw new ArgumentNullException(nameof(item));
            _dbContext.TodoItems.Add(item);
            await _dbContext.SaveChangesAsync(ct);
            return item;
        }
      

        public async Task DeleteAsync(TodoItem item, CancellationToken ct = default)
        {
           _dbContext.TodoItems.Remove(item);
            await _dbContext.SaveChangesAsync(ct);
        }

        public Task<List<TodoItem>> GetAllAsync(CancellationToken ct = default) => _dbContext.TodoItems.OrderByDescending(x => x.Id).ToListAsync(ct);
       

        public Task<TodoItem?> GetByIdAsync(int id, CancellationToken ct = default) => _dbContext.TodoItems.FirstOrDefaultAsync(x => x.Id == id,ct);
        

        public async Task UpdateAsync(TodoItem item, CancellationToken ct = default)
        {
            _dbContext.TodoItems.Update(item);
            await _dbContext.SaveChangesAsync(ct);
        }
    }

}
