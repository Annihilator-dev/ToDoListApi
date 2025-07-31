using Microsoft.AspNetCore.Mvc;
using TodoListApi.DTOs;
using TodoListApi.Services;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TodoListApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly TodoService _service;
        public TodoController(TodoService service) => _service = service;

        // один фильтр вместо четырёх параметров
        [HttpGet]
        public async Task<ActionResult<List<TodoItemDto>>> GetAll([FromQuery] TodoItemFilter filter)
        {
            var items = await _service.GetFilteredAsync(filter);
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

            return Ok(new TodoItemDto
            {
                Id          = item.Id,
                Title       = item.Title,
                Description = item.Description,
                DueDate     = item.DueDate,
                IsCompleted = item.IsCompleted,
                CategoryId  = item.CategoryId,
                Tags        = item.Tags.Select(t => t.Name).ToList()
            });
        }

        [HttpPost]
        public async Task<ActionResult<TodoItemDto>> Create([FromBody] CreateTodoItemDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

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
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTodoItemDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var ok = await _service.UpdateWithTagsAsync(id, dto);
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
