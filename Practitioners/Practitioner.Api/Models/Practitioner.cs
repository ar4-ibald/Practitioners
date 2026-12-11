using System.ComponentModel.DataAnnotations;

namespace Practitioners.Api.Models;

public class Practitioner
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [MaxLength(100)] public string FirstName { get; set; } = "";
    [MaxLength(100)] public string LastName { get; set; } = "";
    [MaxLength(20)] public string? Phone { get; set; }
    [MaxLength(100)] public string? Speciality { get; set; }
    [MaxLength(200)] public string? PlaceOfWork { get; set; }
    [MaxLength(150)] public string? Email { get; set; }
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public uint Version { get; set; }

    [MaxLength(100)] public string? SourceEventId { get; set; }

    public bool IsDeleted { get; set; } = false;

    //public NpgsqlTypes.NpgsqlTsVector SearchVector { get; set; } = null!;
}