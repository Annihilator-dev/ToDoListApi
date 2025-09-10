namespace TodoListApi.DTOs
{
    /// <summary>
    /// Обертка для результатов с пагинацией
    /// </summary>
    /// <typeparam name="T">Тип элементов в списке</typeparam>
    public class PagedResult<T>
    {
        /// <summary>
        /// Список элементов текущей страницы
        /// </summary>
        public List<T> Items { get; set; } = new();
        
        /// <summary>
        /// Общее количество элементов
        /// </summary>
        public int TotalCount { get; set; }
        
        /// <summary>
        /// Номер текущей страницы
        /// </summary>
        public int Page { get; set; }
        
        /// <summary>
        /// Размер страницы
        /// </summary>
        public int PageSize { get; set; }
        
        /// <summary>
        /// Общее количество страниц
        /// </summary>
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        
        /// <summary>
        /// Есть ли предыдущая страница
        /// </summary>
        public bool HasPreviousPage => Page > 1;
        
        /// <summary>
        /// Есть ли следующая страница
        /// </summary>
        public bool HasNextPage => Page < TotalPages;
    }
}



