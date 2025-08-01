using System.ComponentModel.DataAnnotations;

namespace TodoListApi.DTOs
{
    /// <summary>
    /// DTO для создания новой категории.
    /// </summary>
    public class CreateCategoryDto
    {
        [Required(ErrorMessage = "Название категории обязательно")]
        [StringLength(100, ErrorMessage = "Не более 100 символов")]
        public string Name { get; set; } = string.Empty;
    }
}