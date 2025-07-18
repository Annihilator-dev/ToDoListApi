using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApi.Data;
using TodoListApi.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TodoListApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TagController : ControllerBase
    {
        private readonly AppDbContext _context;
        public TagController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<List<Tag>>> GetAll()
        {
            var tags = await _context.Tags.ToListAsync();
            return Ok(tags);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Tag>> Get(int id)
        {
            var tag = await _context.Tags
                .Include(t => t.TodoItems)
                .FirstOrDefaultAsync(t => t.Id == id);

            return tag == null ? NotFound() : Ok(tag);
        }

        [HttpPost]
        public async Task<ActionResult<Tag>> Create([FromBody] string name)
        {
            var tag = new Tag { Name = name };
            _context.Tags.Add(tag);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = tag.Id }, tag);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var tag = await _context.Tags
                .Include(t => t.TodoItems)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tag == null) return NotFound();
            if (tag.TodoItems.Any())
                return BadRequest("Tag is in use.");

            _context.Tags.Remove(tag);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}