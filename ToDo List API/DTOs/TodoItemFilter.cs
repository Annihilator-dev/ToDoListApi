using System;

namespace TodoListApi.DTOs
{
    /// <summary>
    /// Параметры фильтрации и пагинации для GET /api/todo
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
        
        /// <summary>Номер страницы (начиная с 1, по умолчанию 1)</summary>
        public int Page 
        { 
            get => _page; 
            set => _page = Math.Max(value, 1); 
        }
        private int _page = 1;
        
        /// <summary>Размер страницы (по умолчанию 10, максимум 100)</summary>
        public int PageSize 
        { 
            get => _pageSize; 
            set => _pageSize = Math.Min(Math.Max(value, 1), 100); 
        }
        private int _pageSize = 10;
    }
}