namespace TodoListApi.DTOs
{
    /// <summary>
    /// DTO для вывода тега.
    /// </summary>
    public class TagDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}