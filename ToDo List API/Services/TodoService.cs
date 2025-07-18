using Microsoft.EntityFrameworkCore;
using TodoListApi.Data;
using TodoListApi.DTOs;
using TodoListApi.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TodoListApi.Services
{
    public class TodoService
    {
        private readonly AppDbContext _context;
        public TodoService(AppDbContext context) => _context = context;

        /// <summary>
        /// Создаёт новую задачу вместе с привязкой тегов (существующие теги ищет, новые создаёт).
        /// </summary>
        public async Task<TodoItem> CreateWithTagsAsync(CreateTodoItemDto dto)
        {
            // находим уже существующие теги по именам
            var existingTags = await _context.Tags
                .Where(t => dto.Tags.Contains(t.Name))
                .ToListAsync();

            // создаём все новые теги, которых ещё нет в БД
            var newTags = dto.Tags
                .Except(existingTags.Select(t => t.Name))
                .Select(name => new Tag { Name = name })
                .ToList();

            _context.Tags.AddRange(newTags);
            // объединяем
            var allTags = existingTags.Concat(newTags).ToList();

            var item = new TodoItem
            {
                Title       = dto.Title,
                Description = dto.Description,
                DueDate     = dto.DueDate.HasValue? DateTime.SpecifyKind(dto.DueDate.Value, DateTimeKind.Utc):null,
                CategoryId  = dto.CategoryId,
                Tags        = allTags
            };

            _context.TodoItems.Add(item);
            await _context.SaveChangesAsync();
            return item;
        }

        /// <summary>
        /// Возвращает отфильтрованный список задач:
        /// по статусу, категории, тегу и сортировке.
        /// </summary>
        public async Task<List<TodoItem>> GetFilteredAsync(
            bool? completed,
            int? categoryId,
            string? sort,
            string? tag)
        {
            var query = _context.TodoItems
                .Include(t => t.Category)
                .Include(t => t.Tags)
                .AsQueryable();

            if (completed.HasValue)
                query = query.Where(x => x.IsCompleted == completed.Value);

            if (categoryId.HasValue)
                query = query.Where(x => x.CategoryId == categoryId.Value);

            if (!string.IsNullOrWhiteSpace(tag))
                query = query.Where(x => x.Tags.Any(t => t.Name == tag));

            query = sort?.ToLower() switch
            {
                "duedate_asc"  => query.OrderBy(x => x.DueDate),
                "duedate_desc" => query.OrderByDescending(x => x.DueDate),
                _              => query.OrderBy(x => x.Id)
            };

            return await query.ToListAsync();
        }

        /// <summary>
        /// Обновляет задачу по ID, включая полный список тегов.
        /// </summary>
        public async Task<bool> UpdateWithTagsAsync(int id, UpdateTodoItemDto dto)
        {
            var item = await _context.TodoItems
                .Include(t => t.Tags)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (item == null) return false;

            // обновляем простые поля
            item.Title       = dto.Title;
            item.Description = dto.Description;
            item.DueDate     = dto.DueDate;
            item.IsCompleted = dto.IsCompleted;
            item.CategoryId  = dto.CategoryId;

            // находим существующие теги из DTO
            var existingTags = await _context.Tags
                .Where(t => dto.Tags.Contains(t.Name))
                .ToListAsync();

            // создаём новые теги, которых нет в БД
            var newTags = dto.Tags
                .Except(existingTags.Select(t => t.Name))
                .Select(name => new Tag { Name = name })
                .ToList();

            // сбрасываем старые привязки и добавляем заново
            item.Tags.Clear();
            foreach (var t in existingTags) item.Tags.Add(t);
            foreach (var t in newTags)      item.Tags.Add(t);

            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Возвращает задачу по ID, включая Category и Tags.
        /// </summary>
        public async Task<TodoItem?> GetByIdAsync(int id)
            => await _context.TodoItems
                .Include(t => t.Category)
                .Include(t => t.Tags)
                .FirstOrDefaultAsync(x => x.Id == id);

        /// <summary>
        /// Обновляет только простые поля (без тегов).
        /// </summary>
        public async Task<bool> UpdateAsync(
            int id,
            string title,
            string? description,
            DateTime? dueDate,
            bool isCompleted,
            int categoryId)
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

        /// <summary>
        /// Удаляет задачу.
        /// </summary>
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
