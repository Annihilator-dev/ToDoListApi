using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApi.Data;
using TodoListApi.Models;

namespace TodoListApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoryController : ControllerBase
    {
        private readonly AppDbContext _context;
        public CategoryController(AppDbContext context) => _context = context;

        [HttpGet]
        public async Task<ActionResult<List<Category>>> GetAll()
            => Ok(await _context.Categories.ToListAsync());

        [HttpPost]
        public async Task<ActionResult<Category>> Create([FromBody] string name)
        {
            var cat = new Category { Name = name };
            _context.Categories.Add(cat);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetAll), new { id = cat.Id }, cat);
        }
    }
}