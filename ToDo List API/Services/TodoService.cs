using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TodoListApi.DTOs;
using TodoListApi.Models;
using TodoListApi.Repositories;

namespace TodoListApi.Services
{
    public class TodoService
    {
        private readonly ITodoRepository _repo;

        public TodoService(ITodoRepository repo) => _repo = repo;

        public Task<List<TodoItem>> GetAllAsync() => _repo.GetAllAsync();

        public Task<TodoItem?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

        public Task<List<TodoItem>> GetFilteredAsync(TodoItemFilter filter)
            => _repo.GetFilteredAsync(filter);

        public async Task<TodoItem> CreateWithTagsAsync(CreateTodoItemDto dto)
        {
            var tags = await _repo.EnsureTagsExistAsync(dto.Tags);

            var item = new TodoItem
            {
                Title       = dto.Title,
                Description = dto.Description,
                DueDate     = dto.DueDate,
                CategoryId  = dto.CategoryId,
                IsCompleted = false,
                Tags        = tags
            };

            await _repo.AddAsync(item);
            return item;
        }

        public async Task<bool> UpdateWithTagsAsync(int id, UpdateTodoItemDto dto)
        {
            var item = await _repo.GetByIdAsync(id);
            if (item == null) return false;

            item.Title       = dto.Title;
            item.Description = dto.Description;
            item.DueDate     = dto.DueDate;
            item.IsCompleted = dto.IsCompleted;
            item.CategoryId  = dto.CategoryId;

            var tags = await _repo.EnsureTagsExistAsync(dto.Tags);
            item.Tags.Clear();
            foreach (var t in tags)
                item.Tags.Add(t);

            await _repo.UpdateAsync(item);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _repo.GetByIdAsync(id);
            if (existing == null) return false;

            await _repo.DeleteAsync(existing);
            return true;
        }
    }
}
