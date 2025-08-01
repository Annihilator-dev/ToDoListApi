using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TodoListApi.DTOs;
using TodoListApi.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TodoListApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TodoController : ControllerBase
    {
        private readonly TodoService _service;
        private readonly IMapper _mapper;

        public TodoController(TodoService service, IMapper mapper)
        {
            _service = service;
            _mapper  = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<List<TodoItemDto>>> GetAll([FromQuery] TodoItemFilter filter)
        {
            var items = await _service.GetFilteredAsync(filter);
            // Автоматический маппинг
            return Ok(_mapper.Map<List<TodoItemDto>>(items));
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TodoItemDto>> GetById(int id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(_mapper.Map<TodoItemDto>(item));
        }

        [HttpPost]
        public async Task<ActionResult<TodoItemDto>> Create([FromBody] CreateTodoItemDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var item = await _service.CreateWithTagsAsync(dto);
            var resultDto = _mapper.Map<TodoItemDto>(item);
            return CreatedAtAction(nameof(GetById), new { id = resultDto.Id }, resultDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTodoItemDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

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
