using elektrijaam.Data;
using elektrijaam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace elektrijaam.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ConsumersController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public ConsumersController(ApplicationDbContext db) => _db = db;

    [HttpGet]
    public async Task<IEnumerable<Consumer>> GetAll()
        => await _db.Consumers
            .Include(c => c.ContactInfo)
            .Include(c => c.Location)
            .AsNoTracking()
            .ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Consumer>> Get(int id)
    {
        var item = await _db.Consumers
            .Include(c => c.ContactInfo)
            .Include(c => c.Location)
            .FirstOrDefaultAsync(c => c.Id == id);
        return item is null ? NotFound() : item;
    }

    [HttpPost]
    public async Task<ActionResult<Consumer>> Create(Consumer consumer)
    {
        // Optional: validate referenced entities exist
        if (!await _db.ContactInfos.AnyAsync(x => x.Id == consumer.ContactInfoId))
            return BadRequest("Kontaktandmed ei leitud.");
        if (!await _db.Locations.AnyAsync(x => x.Id == consumer.LocationId))
            return BadRequest("Asukoht ei leitud.");

        _db.Consumers.Add(consumer);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = consumer.Id }, consumer);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Consumer consumer)
    {
        if (id != consumer.Id) return BadRequest("Id mismatch.");
        _db.Entry(consumer).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Consumers.FindAsync(id);
        if (item is null) return NotFound();
        _db.Consumers.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}