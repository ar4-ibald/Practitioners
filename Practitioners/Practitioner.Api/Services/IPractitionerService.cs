using Practitioners.Api.Dtos;
using Practitioners.Api.Models;

public enum UpdateResult { Ok, NotFound, Conflict }

public interface IPractitionerService
{
    Task<Practitioner?> GetByIdAsync(Guid id);
    Task<(IReadOnlyList<Practitioner> Items, int Total)> SearchAsync(
        string? firstName, string? lastName, string? speciality,
        bool? isActive, string? q, int count, int offset);
    Task<Practitioner> CreateAsync(PractitionerCreateDto dto);
    Task<(UpdateResult, Practitioner?)> UpdateAsync(Guid id, PractitionerUpdateDto dto);
    Task<bool> DeleteAsync(Guid id);
}