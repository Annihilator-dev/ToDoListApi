using Microsoft.AspNetCore.Mvc;
using TodoListApi.DTOs;
using TodoListApi.Models;
using TodoListApi.Services;

namespace TodoListApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TodoController : ControllerBase
{
    private readonly TodoService _svc;
    public TodoController(TodoService svc) => _svc = svc;

    [HttpGet]
    public async Task<ActionResult<List<TodoItemDto>>> GetAll(
        [FromQuery] bool? completed,
        [FromQuery] int? categoryId,
        [FromQuery] string? sort)
    {
        var items = await _svc.GetFilteredAsync(completed, categoryId, sort);
        var dto = items.Select(i => new TodoItemDto {
            Id          = i.Id,
            Title       = i.Title,
            Description = i.Description,
            DueDate     = i.DueDate,
            IsCompleted = i.IsCompleted,
            CategoryId  = i.CategoryId,
            Tags        = i.Tags.Select(t => t.Name).ToList()
        }).ToList();
        return Ok(dto);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TodoItemDto>> GetById(int id)
    {
        var i = await _svc.GetByIdAsync(id);
        if (i == null) return NotFound();
        var dto = new TodoItemDto {
            Id          = i.Id,
            Title       = i.Title,
            Description = i.Description,
            DueDate     = i.DueDate,
            IsCompleted = i.IsCompleted,
            CategoryId  = i.CategoryId,
            Tags        = i.Tags.Select(t => t.Name).ToList()
        };
        return Ok(dto);
    }

    [HttpPost]
    public async Task<ActionResult<TodoItemDto>> Create([FromBody] CreateTodoItemDto m)
    {
        var i = await _svc.CreateWithTagsAsync(m);
        var dto = new TodoItemDto {
            Id          = i.Id,
            Title       = i.Title,
            Description = i.Description,
            DueDate     = i.DueDate,
            IsCompleted = i.IsCompleted,
            CategoryId  = i.CategoryId,
            Tags        = i.Tags.Select(t => t.Name).ToList()
        };
        return CreatedAtAction(nameof(GetById), new { id = dto.Id }, dto);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] TodoItem m)
    {
        var ok = await _svc.UpdateAsync(id, m.Title, m.Description, m.DueDate, m.IsCompleted, m.CategoryId);
        return ok ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ok = await _svc.DeleteAsync(id);
        return ok ? NoContent() : NotFound();
    }
}
