using System.ComponentModel.DataAnnotations;

namespace ToDo_List_API.Models
{
    public class TodoItem
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }
        public DateTime? DueDate    { get; set; }
        public bool IsCompleted     { get; set; }

        public int CategoryId       { get; set; }
        public Category? Category   { get; set; }

        public List<Tag> Tags       { get; set; } = new();
    }
}