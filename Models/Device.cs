using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace elektrijaam.Models;

public class Device
{
    public int Id { get; set; }

    // nimetus
    [Required, MaxLength(128)]
    public string Name { get; set; } = default!;

    // tootja
    [Required, MaxLength(128)]
    public string Manufacturer { get; set; } = default!;

    // järgmine hooldusaeg kuupäevana
    [Required]
    public DateTime NextServiceAt { get; set; }

    // soetusmaksumus
    [Column(TypeName = "decimal(18,2)")]
    public decimal AcquisitionCost { get; set; }

    // jääkmaksumus
    [Column(TypeName = "decimal(18,2)")]
    public decimal ResidualValue { get; set; }

    // aktiivne (kahend)
    public bool IsActive { get; set; } = true;
}