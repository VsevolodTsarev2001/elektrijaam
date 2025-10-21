using elektrijaam.Data;
using elektrijaam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace elektrijaam.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ContactInfosController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public ContactInfosController(ApplicationDbContext db) => _db = db;

    [HttpGet]
    public async Task<IEnumerable<ContactInfo>> GetAll()
        => await _db.ContactInfos.AsNoTracking().ToListAsync();

    [HttpPost]
    public async Task<ActionResult<ContactInfo>> Create(ContactInfo ci)
    {
        _db.ContactInfos.Add(ci);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = ci.Id }, ci);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ContactInfo>> Get(int id)
        => await _db.ContactInfos.FindAsync(id) switch
        {
            null => NotFound(),
            var found => found
        };

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ContactInfo ci)
    {
        if (id != ci.Id) return BadRequest();
        _db.Entry(ci).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var ci = await _db.ContactInfos.FindAsync(id);
        if (ci is null) return NotFound();
        _db.ContactInfos.Remove(ci);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}