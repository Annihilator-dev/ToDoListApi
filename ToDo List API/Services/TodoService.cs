using Microsoft.EntityFrameworkCore;
using ToDo_List_API.Data;
using ToDo_List_API.DTOs;
using ToDo_List_API.Models;

namespace ToDo_List_API.Services
{
    public class TodoService
    {
        private readonly AppDbContext _context;
        public TodoService(AppDbContext context) => _context = context;

        // метод создания задачи вместе с тегами
        public async Task<TodoItem> CreateWithTagsAsync(CreateTodoItemDto dto)
        {
            // найти существующие теги
            var tags = await _context.Tags
                .Where(t => dto.Tags.Contains(t.Name))
                .ToListAsync();

            // создать новые для оставшихся имён
            var newTags = dto.Tags
                .Except(tags.Select(t => t.Name))
                .Select(name => new Tag { Name = name })
                .ToList();

            tags.AddRange(newTags);

            var item = new TodoItem
            {
                Title       = dto.Title,
                Description = dto.Description,
                DueDate     = dto.DueDate,
                CategoryId  = dto.CategoryId,
                Tags        = tags
            };

            _context.TodoItems.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        // остальные методы остаются без изменений
        public async Task<List<TodoItem>> GetFilteredAsync(bool? completed, int? categoryId, string? sort)
        {
            var query = _context.TodoItems
                .Include(t => t.Category)
                .Include(t => t.Tags)
                .AsQueryable();

            if (completed.HasValue)
                query = query.Where(x => x.IsCompleted == completed.Value);
            if (categoryId.HasValue)
                query = query.Where(x => x.CategoryId == categoryId.Value);

            query = sort?.ToLower() switch
            {
                "duedate_asc"  => query.OrderBy(x => x.DueDate),
                "duedate_desc" => query.OrderByDescending(x => x.DueDate),
                _              => query.OrderBy(x => x.Id)
            };

            return await query.ToListAsync();
        }

        public async Task<TodoItem?> GetByIdAsync(int id)
            => await _context.TodoItems
                .Include(t => t.Category)
                .Include(t => t.Tags)
                .FirstOrDefaultAsync(x => x.Id == id);

        public async Task<bool> UpdateAsync(int id, string title, string? description, DateTime? dueDate, bool isCompleted, int categoryId)
        {
            var item = await _context.TodoItems.FindAsync(id);
            if (item == null) return false;
            item.Title       = title;
            item.Description = description;
            item.DueDate     = dueDate;
            item.IsCompleted = isCompleted;
            item.CategoryId  = categoryId;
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
