using System;
using System.Collections.Generic;

namespace TodoListApi.DTOs
{
    public class UpdateTodoItemDto
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public bool IsCompleted { get; set; }
        public int CategoryId { get; set; }
        public List<string> Tags { get; set; } = new();
    }
}