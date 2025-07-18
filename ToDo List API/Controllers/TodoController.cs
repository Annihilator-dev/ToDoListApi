using Microsoft.AspNetCore.Mvc;
using ToDo_List_API.DTOs;
using ToDo_List_API.Models;
using ToDo_List_API.Services;

namespace ToDo_List_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly TodoService _service;
        public TodoController(TodoService service) => _service = service;
        
        [HttpGet]
        public async Task<ActionResult<List<TodoItemDto>>> GetAll(
            [FromQuery] bool? completed,
            [FromQuery] int? categoryId,
            [FromQuery] string? sort)
        {
            var items = await _service.GetFilteredAsync(completed, categoryId, sort);
            var dto = items.Select(item => new TodoItemDto
            {
                Id          = item.Id,
                Title       = item.Title,
                Description = item.Description,
                DueDate     = item.DueDate,
                IsCompleted = item.IsCompleted,
                CategoryId  = item.CategoryId,
                Tags        = item.Tags.Select(t => t.Name).ToList()
            }).ToList();
            return Ok(dto);
        }
        
        [HttpGet("{id}")]
        public async Task<ActionResult<TodoItemDto>> GetById(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();

            var dto = new TodoItemDto
            {
                Id          = item.Id,
                Title       = item.Title,
                Description = item.Description,
                DueDate     = item.DueDate,
                IsCompleted = item.IsCompleted,
                CategoryId  = item.CategoryId,
                Tags        = item.Tags.Select(t => t.Name).ToList()
            };
            return Ok(dto);
        }
        
        [HttpPost]
        public async Task<ActionResult<TodoItemDto>> Create([FromBody] CreateTodoItemDto dto)
        {
            var item = await _service.CreateWithTagsAsync(dto);
            var result = new TodoItemDto
            {
                Id          = item.Id,
                Title       = item.Title,
                Description = item.Description,
                DueDate     = item.DueDate,
                IsCompleted = item.IsCompleted,
                CategoryId  = item.CategoryId,
                Tags        = item.Tags.Select(t => t.Name).ToList()
            };
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TodoItem model)
        {
            var ok = await _service.UpdateAsync(
                id,
                model.Title,
                model.Description,
                model.DueDate,
                model.IsCompleted,
                model.CategoryId);
            return ok ? NoContent() : NotFound();
        }
        
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _service.DeleteAsync(id);
            return ok ? NoContent() : NotFound();
        }
    }
}
