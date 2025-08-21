using System.Collections.Generic;
using System.Threading.Tasks;
using TodoListApi.DTOs;
using TodoListApi.Models;

namespace TodoListApi.Repositories
{
    /// <summary>
    /// Репозиторий для работы с задачами и связанными тегами.
    /// Весь доступ к БД уезжает отсюда, сервис — только оркеструет логику.
    /// </summary>
    public interface ITodoRepository
    {
        Task<List<TodoItem>> GetAllAsync();
        Task<TodoItem?> GetByIdAsync(int id);
        Task<List<TodoItem>> GetFilteredAsync(TodoItemFilter filter);
        
        /// <summary>
        /// Получает общее количество отфильтрованных задач
        /// </summary>
        Task<int> GetFilteredCountAsync(TodoItemFilter filter);
        
        /// <summary>
        /// Получает отфильтрованные задачи с пагинацией
        /// </summary>
        Task<List<TodoItem>> GetFilteredPagedAsync(TodoItemFilter filter);

        /// <summary>
        /// Гарантирует наличие тегов с указанными именами в БД:
        /// найдёт существующие, добавит недостающие и вернёт общий список.
        /// </summary>
        Task<List<Tag>> EnsureTagsExistAsync(IEnumerable<string> names);

        Task AddAsync(TodoItem item);
        Task UpdateAsync(TodoItem item);
        Task DeleteAsync(TodoItem item);
    }
}