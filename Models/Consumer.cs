using System.ComponentModel.DataAnnotations;

namespace elektrijaam.Models;

public class Consumer
{
    public int Id { get; set; }

    [Required, MaxLength(128)]
    public string Name { get; set; } = default!; // Tarbija nimi

    // Kontaktandmed (FK)
    [Required]
    public int ContactInfoId { get; set; }
    public ContactInfo ContactInfo { get; set; } = default!;

    // Asukoht (FK)
    [Required]
    public int LocationId { get; set; }
    public Location Location { get; set; } = default!;
}