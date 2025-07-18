using System.ComponentModel.DataAnnotations;

namespace ToDo_List_API.Models;

public class Tag
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public List<TodoItem> TodoItems { get; set; } = new();
}