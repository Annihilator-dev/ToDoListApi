using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using TodoListApi.DTOs;
using TodoListApi.Services;

namespace TodoListApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly TodoService _service;
        private readonly IMapper _mapper;
        private readonly ILogger<TodoController> _logger;

        public TodoController(TodoService service, IMapper mapper, ILogger<TodoController> logger)
        {
            _service = service;
            _mapper = mapper;
            _logger = logger;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<TodoItemDto>>> GetAll([FromQuery] TodoItemFilter filter)
        {
            _logger.LogDebug("GET /api/todo with filter: {@Filter}", filter);

            var pagedResult = await _service.GetFilteredPagedAsync(filter);
            var dto = _mapper.Map<List<TodoItemDto>>(pagedResult.Items);
            
            var result = new PagedResult<TodoItemDto>
            {
                Items = dto,
                TotalCount = pagedResult.TotalCount,
                Page = pagedResult.Page,
                PageSize = pagedResult.PageSize
            };
            
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<TodoItemDto>> Create([FromBody] CreateTodoItemDto dto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Невалидная модель при создании задачи: {@ModelState}", ModelState);
                return BadRequest(ModelState);
            }

            var item = await _service.CreateWithTagsAsync(dto);
            var result = _mapper.Map<TodoItemDto>(item);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TodoItemDto>> GetById(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();

            return Ok(_mapper.Map<TodoItemDto>(item));
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTodoItemDto dto)
        {
            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Невалидная модель при обновлении ID={Id}: {@ModelState}", id, ModelState);
                return BadRequest(ModelState);
            }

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
