namespace TodoListApi.DTOs
{
    /// <summary>
    /// DTO для вывода категории.
    /// </summary>
    public class CategoryDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}