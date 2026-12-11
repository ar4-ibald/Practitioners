// Dtos/PractitionerCreateDto.cs
using System.ComponentModel.DataAnnotations;

namespace Practitioners.Api.Dtos;

public class PractitionerCreateDto
{
    [Required, MaxLength(100)]
    public string FirstName { get; set; } = "";

    [Required, MaxLength(100)]
    public string LastName { get; set; } = "";

    [MaxLength(20), Phone]
    public string? Phone { get; set; }

    [MaxLength(100)]
    public string? Speciality { get; set; }

    [MaxLength(200)]
    public string? PlaceOfWork { get; set; }

    [MaxLength(150), EmailAddress]
    public string? Email { get; set; }

    public bool? IsActive { get; set; }

    // Опционально: для идемпотентного создания через API (а не только через Kafka)
    [MaxLength(100)]
    public string? SourceEventId { get; set; }
}