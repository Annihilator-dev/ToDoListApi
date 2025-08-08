using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace TodoListApi.DTOs
{
    public class UpdateTodoItemDto
    {
        [Required(ErrorMessage = "Поле 'Title' обязательно")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Длина от 3 до 100 символов")]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000, ErrorMessage = "Максимум 1000 символов")]
        public string? Description { get; set; }

        [Required(ErrorMessage = "Дата выполнения обязательна")]
        [DataType(DataType.Date)]
        public DateTime? DueDate { get; set; }

        [Required(ErrorMessage = "Поле 'IsCompleted' обязательно")]
        public bool IsCompleted { get; set; }

        [Required(ErrorMessage = "CategoryId обязателен")]
        [Range(1, int.MaxValue, ErrorMessage = "CategoryId должен быть положительным числом")]
        public int CategoryId { get; set; }

        public List<string> Tags { get; set; } = new();
    }
}