using System;

namespace TodoListApi.DTOs
{
    /// <summary>
    /// Параметры фильтрации для GET /api/todo
    /// </summary>
    public class TodoItemFilter
    {
        /// <summary>Фильтр по статусу: true — только выполненные, false — только невыполненные, null — без фильтра</summary>
        public bool? Completed { get; set; }

        /// <summary>Фильтр по категории: идентификатор категории, null — без фильтра</summary>
        public int? CategoryId { get; set; }

        /// <summary>Сортировка: "duedate_asc" или "duedate_desc", null или другое — по умолчанию по Id</summary>
        public string? Sort { get; set; }

        /// <summary>Фильтр по тегу: имя тега (точное совпадение), null — без фильтра</summary>
        public string? Tag { get; set; }
    }
}