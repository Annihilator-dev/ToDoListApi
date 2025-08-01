using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TodoListApi.Data;
using TodoListApi.DTOs;
using TodoListApi.Models;

namespace TodoListApi.Services
{
    public class TodoService
    {
        private readonly AppDbContext _context;
        public TodoService(AppDbContext context) => _context = context;

        /// <summary>
        /// Создание задачи вместе с тегами (существующие — привязать, новые — создать).
        /// </summary>
        public async Task<TodoItem> CreateWithTagsAsync(CreateTodoItemDto dto)
        {
            var existing = await _context.Tags
                .Where(t => dto.Tags.Contains(t.Name))
                .ToListAsync();

            var toCreate = dto.Tags
                .Except(existing.Select(t => t.Name))
                .Select(name => new Tag { Name = name })
                .ToList();

            existing.AddRange(toCreate);

            var item = new TodoItem
            {
                Title = dto.Title,
                Description = dto.Description,
                DueDate     = dto.DueDate,
                CategoryId  = dto.CategoryId,
                Tags = existing
            };

            _context.TodoItems.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        /// <summary>
        /// Обновление задачи вместе с тегами.
        /// </summary>
        public async Task<bool> UpdateWithTagsAsync(int id, UpdateTodoItemDto dto)
        {
            var item = await _context.TodoItems
                .Include(t => t.Tags)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (item == null) return false;

            item.Title = dto.Title;
            item.Description = dto.Description;
            item.DueDate = dto.DueDate;
            item.IsCompleted = dto.IsCompleted;
            item.CategoryId  = dto.CategoryId;

            var existing = await _context.Tags
                .Where(t => dto.Tags.Contains(t.Name))
                .ToListAsync();

            var toCreate = dto.Tags
                .Except(existing.Select(t => t.Name))
                .Select(name => new Tag { Name = name })
                .ToList();

            // Сброс и привязка новых тегов
            item.Tags.Clear();
            item.Tags.AddRange(existing.Concat(toCreate));

            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Получение списка задач по фильтру.
        /// </summary>
        public async Task<List<TodoItem>> GetFilteredAsync(TodoItemFilter filter)
        {
            var query = _context.TodoItems
                .Include(t => t.Category)
                .Include(t => t.Tags)
                .AsQueryable();

            if (filter.Completed.HasValue)
                query = query.Where(x => x.IsCompleted == filter.Completed.Value);

            if (filter.CategoryId.HasValue)
                query = query.Where(x => x.CategoryId == filter.CategoryId.Value);

            if (!string.IsNullOrWhiteSpace(filter.Tag))
                query = query.Where(x => x.Tags.Any(t => t.Name == filter.Tag));

            query = filter.Sort?.ToLower() switch
            {
                "duedate_asc"  => query.OrderBy(x => x.DueDate),
                "duedate_desc" => query.OrderByDescending(x => x.DueDate),
                _              => query.OrderBy(x => x.Id)
            };

            return await query.ToListAsync();
        }

        /// <summary>Получение по Id (с тегами и категорией).</summary>
        public async Task<TodoItem?> GetByIdAsync(int id)
            => await _context.TodoItems
                .Include(t => t.Category)
                .Include(t => t.Tags)
                .FirstOrDefaultAsync(x => x.Id == id);

        /// <summary>Простое обновление без тегов.</summary>
        public async Task<bool> UpdateAsync(int id, string title, string? description, 
                                           System.DateTime? dueDate, bool isCompleted, int categoryId)
        {
            var item = await _context.TodoItems.FindAsync(id);
            if (item == null) return false;
            item.Title = title;
            item.Description = description;
            item.DueDate = dueDate;
            item.IsCompleted = isCompleted;
            item.CategoryId  = categoryId;
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>Удаление задачи.</summary>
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
