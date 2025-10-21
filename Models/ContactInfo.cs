using System.ComponentModel.DataAnnotations;

namespace elektrijaam.Models;

public class ContactInfo
{
    public int Id { get; set; }

    [Required, Phone, MaxLength(32)]
    public string PhoneNumber { get; set; } = default!; // telefoninumber

    [Required, EmailAddress, MaxLength(128)]
    public string Email { get; set; } = default!;       // e-mail
}