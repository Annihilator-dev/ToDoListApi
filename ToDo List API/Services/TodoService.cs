using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TodoListApi.Data;
using TodoListApi.Models;

namespace TodoListApi.Services
{
    public class TodoService
    {
        private readonly AppDbContext _context;
        public TodoService(AppDbContext context) => _context = context;

        // Получить все или отфильтрованные задачи
        public async Task<List<TodoItem>> GetFilteredAsync(bool? completed, int? categoryId, string? sort)
        {
            var query = _context.TodoItems.Include(t => t.Category).AsQueryable();

            if (completed.HasValue)
                query = query.Where(x => x.IsCompleted == completed.Value);
            if (categoryId.HasValue)
                query = query.Where(x => x.CategoryId == categoryId.Value);

            query = sort?.ToLower() switch
            {
                "duedate_asc"  => query.OrderBy(x => x.DueDate),
                "duedate_desc" => query.OrderByDescending(x => x.DueDate),
                _               => query.OrderBy(x => x.Id)
            };

            return await query.ToListAsync();
        }

        public async Task<TodoItem?> GetByIdAsync(int id)
            => await _context.TodoItems.Include(t => t.Category).FirstOrDefaultAsync(x => x.Id == id);

        public async Task<TodoItem> CreateAsync(string title, string? description, DateTime? dueDate, int categoryId)
        {
            var item = new TodoItem
            {
                Title = title,
                Description = description,
                DueDate = dueDate,
                CategoryId = categoryId,
                IsCompleted = false
            };
            _context.TodoItems.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async Task<bool> UpdateAsync(int id, string title, string? description, DateTime? dueDate, bool isCompleted, int categoryId)
        {
            var item = await _context.TodoItems.FindAsync(id);
            if (item == null) return false;

            item.Title = title;
            item.Description = description;
            item.DueDate = dueDate;
            item.IsCompleted = isCompleted;
            item.CategoryId = categoryId;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var item = await _context.TodoItems.FindAsync(id);
            if (item == null) return false;
            _context.TodoItems.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}