using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TodoListApi.Data;
using TodoListApi.DTOs;
using TodoListApi.Models;

namespace TodoListApi.Repositories
{
    public class TodoRepository : ITodoRepository
    {
        private readonly AppDbContext _context;

        public TodoRepository(AppDbContext context) => _context = context;

        public async Task<List<TodoItem>> GetAllAsync()
        {
            return await _context.TodoItems
                .Include(t => t.Category)
                .Include(t => t.Tags)
                .ToListAsync();
        }

        public async Task<TodoItem?> GetByIdAsync(int id)
        {
            return await _context.TodoItems
                .Include(t => t.Category)
                .Include(t => t.Tags)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<List<TodoItem>> GetFilteredAsync(TodoItemFilter filter)
        {
            var query = BuildFilteredQuery(filter);
            return await query.ToListAsync();
        }

        public async Task<int> GetFilteredCountAsync(TodoItemFilter filter)
        {
            var query = BuildFilteredQuery(filter);
            return await query.CountAsync();
        }

        public async Task<List<TodoItem>> GetFilteredPagedAsync(TodoItemFilter filter)
        {
            var query = BuildFilteredQuery(filter);
            return await query
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .ToListAsync();
        }

        private IQueryable<TodoItem> BuildFilteredQuery(TodoItemFilter filter)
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

            return query;
        }

        public async Task<List<Tag>> EnsureTagsExistAsync(IEnumerable<string> names)
        {
            var cleaned = (names ?? Array.Empty<string>())
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .Select(n => n.Trim())
                .Distinct(StringComparer.Ordinal)
                .ToList();

            if (cleaned.Count == 0)
                return new List<Tag>();

            var existing = await _context.Tags
                .Where(t => cleaned.Contains(t.Name))
                .ToListAsync();

            var missingNames = cleaned
                .Except(existing.Select(t => t.Name), StringComparer.Ordinal)
                .ToList();

            var newTags = missingNames.Select(n => new Tag { Name = n }).ToList();

            if (newTags.Count > 0)
            {
                _context.Tags.AddRange(newTags);
                await _context.SaveChangesAsync();
            }

            existing.AddRange(newTags);
            return existing;
        }

        public async Task AddAsync(TodoItem item)
        {
            _context.TodoItems.Add(item);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TodoItem item)
        {
            // Если сущность не отслеживается — помечаем на обновление.
            _context.TodoItems.Update(item);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(TodoItem item)
        {
            _context.TodoItems.Remove(item);
            await _context.SaveChangesAsync();
        }
    }
}
