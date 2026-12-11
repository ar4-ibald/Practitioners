// Dtos/PractitionerUpdateDto.cs
using System.ComponentModel.DataAnnotations;

namespace Practitioners.Api.Dtos;

public class PractitionerUpdateDto
{
    [MaxLength(100)]
    public string? FirstName { get; set; }

    [MaxLength(100)]
    public string? LastName { get; set; }

    [MaxLength(20), Phone]
    public string? Phone { get; set; }

    [MaxLength(100)]
    public string? Speciality { get; set; }

    [MaxLength(200)]
    public string? PlaceOfWork { get; set; }

    [MaxLength(150), EmailAddress]
    public string? Email { get; set; }

    public bool? IsActive { get; set; }

    // Optimistic concurrency: если передано и не совпало с БД — 409 Conflict
    public uint? Version { get; set; }
}