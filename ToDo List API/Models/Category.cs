using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace TodoListApi.Models;

public class Category
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; } = string.Empty;

    public List<TodoItem> TodoItems { get; set; } = new();
}