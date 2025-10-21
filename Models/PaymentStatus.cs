using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace elektrijaam.Models;

public class PaymentStatus
{
    public int Id { get; set; }

    // makseseisund (tasutud või mitte)
    public bool IsPaid { get; set; } // true = makstud

    // maksmise tähtaeg
    [Required]
    public DateTime DueDate { get; set; }

    // makstud summa
    [Column(TypeName = "decimal(18,2)")]
    public decimal PaidAmount { get; set; }

    // maksmise kuupäev (nullable)
    public DateTime? PaidAt { get; set; }
}