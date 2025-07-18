using Microsoft.EntityFrameworkCore;
using TodoListApi.Data;
using TodoListApi.DTOs;
using TodoListApi.Models;

namespace TodoListApi.Services;

public class TodoService
{
    private readonly AppDbContext _db;
    public TodoService(AppDbContext db) => _db = db;

    public async Task<TodoItem> CreateWithTagsAsync(CreateTodoItemDto dto)
    {
        // найти существующие метки
        var tags = await _db.Tags
            .Where(t => dto.Tags.Contains(t.Name))
            .ToListAsync();

        // добавить новых
        var newOnes = dto.Tags
            .Except(tags.Select(t => t.Name))
            .Select(n => new Tag { Name = n });
        tags.AddRange(newOnes);

        var item = new TodoItem
        {
            Title       = dto.Title,
            Description = dto.Description,
            DueDate     = dto.DueDate,
            CategoryId  = dto.CategoryId,
            Tags        = tags
        };

        _db.TodoItems.Add(item);
        await _db.SaveChangesAsync();
        return item;
    }

    public async Task<List<TodoItem>> GetFilteredAsync(bool? completed, int? catId, string? sort)
    {
        var q = _db.TodoItems.Include(t => t.Tags).Include(t => t.Category).AsQueryable();
        if (completed.HasValue) q = q.Where(t => t.IsCompleted == completed.Value);
        if (catId     .HasValue) q = q.Where(t => t.CategoryId == catId.Value);

        q = sort?.ToLower() switch
        {
            "duedate_asc"  => q.OrderBy(t => t.DueDate),
            "duedate_desc" => q.OrderByDescending(t => t.DueDate),
            _              => q.OrderBy(t => t.Id)
        };

        return await q.ToListAsync();
    }

    public Task<TodoItem?> GetByIdAsync(int id) =>
        _db.TodoItems.Include(t => t.Tags).Include(t => t.Category)
           .FirstOrDefaultAsync(t => t.Id == id);

    public async Task<bool> UpdateAsync(int id, string title, string? desc, DateTime? due, bool comp, int catId)
    {
        var item = await _db.TodoItems.FindAsync(id);
        if (item == null) return false;
        item.Title       = title;
        item.Description = desc;
        item.DueDate     = due;
        item.IsCompleted = comp;
        item.CategoryId  = catId;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var item = await _db.TodoItems.FindAsync(id);
        if (item == null) return false;
        _db.TodoItems.Remove(item);
        await _db.SaveChangesAsync();
        return true;
    }
}
