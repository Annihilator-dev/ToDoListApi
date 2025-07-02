using System.Collections.Generic;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using TodoListApi.Models;
using TodoListApi.Services;

namespace TodoListApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly TodoService _service;
        public TodoController(TodoService service) => _service = service;

        [HttpGet]
        public async Task<ActionResult<List<TodoItem>>> GetAll([FromQuery] bool? completed, [FromQuery] int? categoryId, [FromQuery] string? sort)
            => Ok(await _service.GetFilteredAsync(completed, categoryId, sort));

        [HttpGet("{id}")]
        public async Task<ActionResult<TodoItem>> GetById(int id)
        {
            var item = await _service.GetByIdAsync(id);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpPost]
        public async Task<ActionResult<TodoItem>> Create([FromBody] TodoItem model)
        {
            var item = await _service.CreateAsync(model.Title, model.Description, model.DueDate, model.CategoryId);
            return CreatedAtAction(nameof(GetById), new { id = item.Id }, item);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] TodoItem model)
        {
            var ok = await _service.UpdateAsync(id, model.Title, model.Description, model.DueDate, model.IsCompleted, model.CategoryId);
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