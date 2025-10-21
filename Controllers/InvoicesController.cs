using elektrijaam.Data;
using elektrijaam.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace elektrijaam.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InvoicesController : ControllerBase
{
    private readonly ApplicationDbContext _db;
    public InvoicesController(ApplicationDbContext db) => _db = db;

    // --- CRUD ---

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Invoice>>> GetAll()
        => Ok(await _db.Invoices
            .Include(i => i.PaymentStatus)
            .Include(i => i.Consumer)
            .AsNoTracking()
            .ToListAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Invoice>> Get(int id)
    {
        var invoice = await _db.Invoices
            .Include(i => i.PaymentStatus)
            .Include(i => i.Consumer)
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == id);

        return invoice is null ? NotFound() : Ok(invoice);
    }

    [HttpPost]
    public async Task<ActionResult<Invoice>> Create([FromBody] Invoice invoice)
    {
        if (!ModelState.IsValid) return ValidationProblem(ModelState);

        // FK olemasolu kontroll
        if (!await _db.Consumers.AnyAsync(x => x.Id == invoice.ConsumerId))
            return BadRequest("Tarbija ei leitud.");
        if (!await _db.PaymentStatuses.AnyAsync(x => x.Id == invoice.PaymentStatusId))
            return BadRequest("Maksestaatus ei leitud.");

        // vältida EF-i topelt-trackimist
        invoice.Consumer = null;
        invoice.PaymentStatus = null;

        _db.Invoices.Add(invoice);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Get), new { id = invoice.Id }, invoice);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] Invoice invoice)
    {
        if (id != invoice.Id) return BadRequest("Id ei ühti.");

        // kontrollime, et arve eksisteerib
        var exists = await _db.Invoices.AsNoTracking().AnyAsync(i => i.Id == id);
        if (!exists) return NotFound();

        // kontrollime FK-sid (soovi korral)
        if (!await _db.Consumers.AnyAsync(x => x.Id == invoice.ConsumerId))
            return BadRequest("Tarbija ei leitud.");
        if (!await _db.PaymentStatuses.AnyAsync(x => x.Id == invoice.PaymentStatusId))
            return BadRequest("Maksestaatus ei leitud.");

        // trackime ainult arvet
        invoice.Consumer = null;
        invoice.PaymentStatus = null;

        _db.Entry(invoice).State = EntityState.Modified;
        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var item = await _db.Invoices.FindAsync(id);
        if (item is null) return NotFound();

        _db.Invoices.Remove(item);
        await _db.SaveChangesAsync();
        return NoContent();
    }

    // --- ERIsoovid / Special endpoints ---

    // 1) Kõik maksmata arved kõikide tarbijate osas
    [HttpGet("unpaid")]
    public async Task<ActionResult<IEnumerable<Invoice>>> GetAllUnpaid()
        => Ok(await _db.Invoices
            .Include(i => i.PaymentStatus)
            .Include(i => i.Consumer)
            .AsNoTracking()
            .Where(i => !i.PaymentStatus!.IsPaid)
            .ToListAsync());

    // 2) Kõik maksmata arved, millel maksetähtaeg ületatud
    [HttpGet("unpaid-overdue")]
    public async Task<ActionResult<IEnumerable<Invoice>>> GetAllUnpaidOverdue()
        => Ok(await _db.Invoices
            .Include(i => i.PaymentStatus)
            .Include(i => i.Consumer)
            .AsNoTracking()
            .Where(i => !i.PaymentStatus!.IsPaid && i.PaymentStatus!.DueDate < DateTime.UtcNow)
            .ToListAsync());

    // 3) Kõik ühe tarbija maksmata arved
    [HttpGet("consumer/{consumerId:int}/unpaid")]
    public async Task<ActionResult<IEnumerable<Invoice>>> GetConsumerUnpaid(int consumerId)
        => Ok(await _db.Invoices
            .Include(i => i.PaymentStatus)
            .Include(i => i.Consumer)
            .AsNoTracking()
            .Where(i => i.ConsumerId == consumerId && !i.PaymentStatus!.IsPaid)
            .ToListAsync());

    // 4) Kõik ühe tarbija maksmata arved, millel maksetähtaeg ületatud
    [HttpGet("consumer/{consumerId:int}/unpaid-overdue")]
    public async Task<ActionResult<IEnumerable<Invoice>>> GetConsumerUnpaidOverdue(int consumerId)
        => Ok(await _db.Invoices
            .Include(i => i.PaymentStatus)
            .Include(i => i.Consumer)
            .AsNoTracking()
            .Where(i => i.ConsumerId == consumerId && !i.PaymentStatus!.IsPaid && i.PaymentStatus!.DueDate < DateTime.UtcNow)
            .ToListAsync());

    // 5) Kõik ühe tarbija arved
    [HttpGet("consumer/{consumerId:int}")]
    public async Task<ActionResult<IEnumerable<Invoice>>> GetConsumerInvoices(int consumerId)
        => Ok(await _db.Invoices
            .Include(i => i.PaymentStatus)
            .Include(i => i.Consumer)
            .AsNoTracking()
            .Where(i => i.ConsumerId == consumerId)
            .ToListAsync());

    // 6) Ühe tarbija kõikide arvete summa kokku (turvaline Sum)
    [HttpGet("consumer/{consumerId:int}/sum")]
    public async Task<ActionResult<decimal>> GetConsumerInvoicesSum(int consumerId)
    {
        var sum = await _db.Invoices
            .Where(i => i.ConsumerId == consumerId)
            .Select(i => (decimal?)i.Amount)
            .SumAsync() ?? 0m;   // не упадёт на пустой выборке

        return Ok(sum);
    }
}
