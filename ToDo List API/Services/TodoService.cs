using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using TodoListApi.DTOs;
using TodoListApi.Models;
using TodoListApi.Repositories;

namespace TodoListApi.Services
{
    /// <summary>
    /// Бизнес-логика задач: фильтрация, создание/обновление с тегами.
    /// Чтение/запись идёт через ITodoRepository.
    /// </summary>
    public class TodoService
    {
        private readonly ITodoRepository _repo;
        private readonly ILogger<TodoService> _logger;

        public TodoService(ITodoRepository repo, ILogger<TodoService> logger)
        {
            _repo = repo;
            _logger = logger;
        }

        public async Task<List<TodoItem>> GetAllAsync()
        {
            _logger.LogDebug("GetAllAsync()");
            var items = await _repo.GetAllAsync();
            _logger.LogInformation("Получено {Count} задач(и)", items.Count);
            return items;
        }

        public async Task<TodoItem?> GetByIdAsync(int id)
        {
            _logger.LogDebug("GetByIdAsync(id={Id})", id);
            var item = await _repo.GetByIdAsync(id);
            if (item == null)
                _logger.LogWarning("Задача id={Id} не найдена", id);
            return item;
        }

        public async Task<List<TodoItem>> GetFilteredAsync(TodoItemFilter filter)
        {
            _logger.LogDebug("GetFilteredAsync: {@Filter}", filter);
            var items = await _repo.GetFilteredAsync(filter);
            _logger.LogInformation("Фильтр вернул {Count} задач(и)", items.Count);
            return items;
        }

        public async Task<PagedResult<TodoItem>> GetFilteredPagedAsync(TodoItemFilter filter)
        {
            _logger.LogDebug("GetFilteredPagedAsync: {@Filter}", filter);
            
            var totalCount = await _repo.GetFilteredCountAsync(filter);
            var items = await _repo.GetFilteredPagedAsync(filter);
            
            var result = new PagedResult<TodoItem>
            {
                Items = items,
                TotalCount = totalCount,
                Page = filter.Page,
                PageSize = filter.PageSize
            };
            
            _logger.LogInformation("Пагинация вернула {Count} задач(и) из {TotalCount} на странице {Page}", 
                items.Count, totalCount, filter.Page);
            
            return result;
        }

        public async Task<TodoItem> CreateWithTagsAsync(CreateTodoItemDto dto)
        {
            try
            {
                var normalizedTags = (dto.Tags ?? new List<string>())
                    .Select(t => (t ?? string.Empty).Trim())
                    .Where(t => t.Length > 0)
                    .Distinct()
                    .ToList();

                var tags = await _repo.EnsureTagsExistAsync(normalizedTags);

                var item = new TodoItem
                {
                    Title       = dto.Title,
                    Description = dto.Description,
                    DueDate     = dto.DueDate,   // DateTime? (остаемся на DateTime)
                    CategoryId  = dto.CategoryId,
                    IsCompleted = false,
                    Tags        = tags
                };

                await _repo.AddAsync(item);

                _logger.LogInformation(
                    "Создана задача Id={Id}, Title='{Title}', Tags=[{Tags}]",
                    item.Id, item.Title, string.Join(", ", normalizedTags));

                return item;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при создании задачи: {@Dto}", dto);
                throw; // поймает global exception middleware и вернёт 500
            }
        }

        public async Task<bool> UpdateWithTagsAsync(int id, UpdateTodoItemDto dto)
        {
            try
            {
                var item = await _repo.GetByIdAsync(id);
                if (item == null)
                {
                    _logger.LogWarning("Попытка обновить несуществующую задачу: Id={Id}", id);
                    return false;
                }

                var before = new
                {
                    item.Title,
                    item.Description,
                    item.DueDate,
                    item.IsCompleted,
                    item.CategoryId,
                    Tags = item.Tags.Select(x => x.Name).ToList()
                };

                item.Title       = dto.Title;
                item.Description = dto.Description;
                item.DueDate     = dto.DueDate;
                item.IsCompleted = dto.IsCompleted;
                item.CategoryId  = dto.CategoryId;

                var normalizedTags = (dto.Tags ?? new List<string>())
                    .Select(t => (t ?? string.Empty).Trim())
                    .Where(t => t.Length > 0)
                    .Distinct()
                    .ToList();

                var tags = await _repo.EnsureTagsExistAsync(normalizedTags);

                item.Tags.Clear();
                foreach (var t in tags)
                    item.Tags.Add(t);

                await _repo.UpdateAsync(item);

                _logger.LogInformation(
                    "Задача Id={Id} обновлена. Было={@Before}, Стало={@After}",
                    id,
                    before,
                    new
                    {
                        item.Title,
                        item.Description,
                        item.DueDate,
                        item.IsCompleted,
                        item.CategoryId,
                        Tags = normalizedTags
                    });

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при обновлении задачи Id={Id}", id);
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var existing = await _repo.GetByIdAsync(id);
                if (existing == null)
                {
                    _logger.LogWarning("Попытка удалить несуществующую задачу: Id={Id}", id);
                    return false;
                }

                await _repo.DeleteAsync(existing);
                _logger.LogInformation("Задача Id={Id} удалена", id);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ошибка при удалении задачи Id={Id}", id);
                throw;
            }
        }
    }
}
