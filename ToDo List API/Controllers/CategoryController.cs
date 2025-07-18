using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TodoListApi.Data;
using TodoListApi.Models;

namespace TodoListApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly AppDbContext _db;
    public CategoryController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<Category>>> GetAll() =>
        Ok(await _db.Categories.ToListAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<Category>> GetById(int id)
    {
        var cat = await _db.Categories.FindAsync(id);
        return cat is not null ? Ok(cat) : NotFound();
    }

    [HttpPost]
    public async Task<ActionResult<Category>> Create([FromBody] Category m)
    {
        _db.Categories.Add(m);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = m.Id }, m);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] Category m)
    {
        if (id != m.Id) return BadRequest();
        _db.Entry(m).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var cat = await _db.Categories.FindAsync(id);
        if (cat == null) return NotFound();
        _db.Categories.Remove(cat);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}