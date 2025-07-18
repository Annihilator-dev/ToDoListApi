namespace ToDo_List_API.DTOs;

public class TodoItemDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public bool IsCompleted { get; set; }
    public int CategoryId { get; set; }
    
    public List<string> Tags { get; set; } = new();
}