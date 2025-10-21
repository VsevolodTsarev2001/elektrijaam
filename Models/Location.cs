using System.ComponentModel.DataAnnotations;

namespace elektrijaam.Models;

public class Location
{
    public int Id { get; set; }

    [Required, MaxLength(128)]
    public string Street { get; set; } = default!; // Tänav

    [Required, MaxLength(16)]
    public string House { get; set; } = default!;  // Maja

    [Required, MaxLength(64)]
    public string City { get; set; } = default!;   // Linn

    [Required, MaxLength(16)]
    public string PostalCode { get; set; } = default!; // Postiindeks
}