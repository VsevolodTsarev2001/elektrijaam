using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace elektrijaam.Models;

public class Invoice
{
    public int Id { get; set; }

    // kuupäev
    [Required]
    public DateTime Date { get; set; }

    // tarbimise kogus (nt kWh, m3; hoian decimal)
    [Column(TypeName = "decimal(18,3)")]
    public decimal Consumption { get; set; }

    // summa
    [Column(TypeName = "decimal(18,2)")]
    public decimal Amount { get; set; }

    // maksestaatus (FK)
    [Required]
    public int PaymentStatusId { get; set; }
    public PaymentStatus PaymentStatus { get; set; } = default!;

    // tarbija (FK)
    [Required]
    public int ConsumerId { get; set; }
    public Consumer Consumer { get; set; } = default!;
}