using elektrijaam.Data;
using elektrijaam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace elektrijaam.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DevicesController : ControllerBase
{
    private readonly ApplicationDbContext _db;

    public DevicesController(ApplicationDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Device>>> GetAll()
        => await _db.Devices.AsNoTracking().ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Device>> Get(int id)
    {
        var item = await _db.Devices.FindAsync(id);
        return item is null ? NotFound() : item;
    }

    [HttpPost]
    public async Task<ActionResult<Device>> Create(Device device)
    {
        // Validation:
        if (device.NextServiceAt.Date < DateTime.UtcNow.Date)
            return BadRequest("Hooldusaeg (NextServiceAt) ei tohi olla minevikus uue seadme lisamisel.");

        if (device.ResidualValue > device.AcquisitionCost)
            return BadRequest("Jääkmaksumus ei tohi olla suurem kui soetusmaksumus.");

        _db.Devices.Add(device);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(Get), new { id = device.Id }, device);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Device device)
    {
        if (id != device.Id) return BadRequest("Id mismatch.");

        // Same business rules also on update:
        if (device.ResidualValue > device.AcquisitionCost)
            return BadRequest("Jääkmaksumus ei tohi olla suurem kui soetusmaksumus.");

        // (For update we allow past NextServiceAt if that’s logical for existing records. 
        // If you want to forbid it on update too, uncomment the next lines.)
        // if (device.NextServiceAt.Date < DateTime.UtcNow.Date)
        //     return BadRequest("Hooldusaeg (NextServiceAt) ei tohi olla minevikus.");

        _db.Entry(device).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Devices.FindAsync(id);
        if (item is null) return NotFound();
        _db.Devices.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // Reporting endpoints for devices:

    // 1) Devices needing service (NextServiceAt in the past)
    [HttpGet("needs-service")]
    public async Task<IEnumerable<Device>> NeedsService()
        => await _db.Devices.Where(d => d.NextServiceAt < DateTime.UtcNow).ToListAsync();

    // 2) Sum of AcquisitionCost for all devices
    [HttpGet("sum-acquisition")]
    public async Task<decimal> SumAcquisition()
        => await _db.Devices.SumAsync(d => d.AcquisitionCost);

    // 3) Sum of ResidualValue for all devices
    [HttpGet("sum-residual")]
    public async Task<decimal> SumResidual()
        => await _db.Devices.SumAsync(d => d.ResidualValue);

    // 4) All inactive devices
    [HttpGet("inactive")]
    public async Task<IEnumerable<Device>> Inactive()
        => await _db.Devices.Where(d => !d.IsActive).ToListAsync();

    // 5) All active devices
    [HttpGet("active")]
    public async Task<IEnumerable<Device>> Active()
        => await _db.Devices.Where(d => d.IsActive).ToListAsync();
}