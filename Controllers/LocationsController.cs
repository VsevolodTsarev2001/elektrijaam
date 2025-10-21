using elektrijaam.Data;
using elektrijaam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace elektrijaam.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LocationsController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public LocationsController(ApplicationDbContext db) => _db = db;

    [HttpGet]
    public async Task<IEnumerable<Location>> GetAll()
        => await _db.Locations.AsNoTracking().ToListAsync();

    [HttpPost]
    public async Task<ActionResult<Location>> Create(Location loc)
    {
        _db.Locations.Add(loc);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = loc.Id }, loc);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Location>> Get(int id)
        => await _db.Locations.FindAsync(id) switch
        {
            null => NotFound(),
            var x => x
        };

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Location loc)
    {
        if (id != loc.Id) return BadRequest();
        _db.Entry(loc).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Locations.FindAsync(id);
        if (item is null) return NotFound();
        _db.Locations.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}