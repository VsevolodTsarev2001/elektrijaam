using elektrijaam.Data;
using elektrijaam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace elektrijaam.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentStatusesController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public PaymentStatusesController(ApplicationDbContext db) => _db = db;

    [HttpGet]
    public async Task<IEnumerable<PaymentStatus>> GetAll()
        => await _db.PaymentStatuses.AsNoTracking().ToListAsync();

    [HttpPost]
    public async Task<ActionResult<PaymentStatus>> Create(PaymentStatus ps)
    {
        _db.PaymentStatuses.Add(ps);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = ps.Id }, ps);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<PaymentStatus>> Get(int id)
        => await _db.PaymentStatuses.FindAsync(id) switch
        {
            null => NotFound(),
            var x => x
        };

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, PaymentStatus ps)
    {
        if (id != ps.Id) return BadRequest();
        _db.Entry(ps).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.PaymentStatuses.FindAsync(id);
        if (item is null) return NotFound();
        _db.PaymentStatuses.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}