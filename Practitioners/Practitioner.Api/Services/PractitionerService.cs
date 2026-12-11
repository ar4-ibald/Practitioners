using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Practitioners.Api.Dtos;
using Practitioners.Api.Models;
using Practitioners.Data;

namespace Practitioners.Api.Services;

public class PractitionerService : IPractitionerService
{
    private readonly AppDbContext _db;
    private readonly IMemoryCache _cache;
    private static readonly TimeSpan CacheTtl = TimeSpan.FromMinutes(5);

    public PractitionerService(AppDbContext db, IMemoryCache cache)
    { _db = db; _cache = cache; }

    public async Task<Practitioner?> GetByIdAsync(Guid id)
    {
        if (_cache.TryGetValue(CacheKeys.ById(id), out Practitioner? cached))
            return cached;

        var p = await _db.Practitioners.AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

        if (p is not null)
            _cache.Set(CacheKeys.ById(id), p, CacheTtl);

        return p;
    }

    public async Task<(IReadOnlyList<Practitioner>, int)> SearchAsync(
        string? firstName, string? lastName, string? speciality,
        bool? isActive, string? q, int count, int offset)
    {
        var query = _db.Practitioners.AsNoTracking().Where(x => !x.IsDeleted);

        if (!string.IsNullOrWhiteSpace(firstName))
            query = query.Where(x => EF.Functions.Like(x.FirstName, $"%{firstName}%"));
        if (!string.IsNullOrWhiteSpace(lastName))
            query = query.Where(x => EF.Functions.Like(x.LastName, $"%{lastName}%"));
        if (!string.IsNullOrWhiteSpace(speciality))
            query = query.Where(x => x.Speciality == speciality);
        if (isActive.HasValue)
            query = query.Where(x => x.IsActive == isActive.Value);

        // Полнотекстовый поиск
        //if (!string.IsNullOrWhiteSpace(q))
        //    query = query.Where(x =>
        //        x.SearchVector.Matches(EF.Functions.PlainToTsQuery("simple", q)));

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(x => x.LastName).ThenBy(x => x.FirstName)
            .Skip(offset).Take(count)
            .ToListAsync();

        return (items, total);
    }

    public async Task<Practitioner> CreateAsync(PractitionerCreateDto dto)
    {
        var p = new Practitioner
        {
            FirstName = dto.FirstName.Trim(),
            LastName = dto.LastName.Trim(),
            Phone = dto.Phone,
            Speciality = dto.Speciality,
            PlaceOfWork = dto.PlaceOfWork,
            Email = dto.Email,
            IsActive = dto.IsActive ?? true
        };
        _db.Practitioners.Add(p);
        await _db.SaveChangesAsync();
        return p;
    }

    public async Task<(UpdateResult, Practitioner?)> UpdateAsync(Guid id, PractitionerUpdateDto dto)
    {
        var p = await _db.Practitioners.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        if (p is null) return (UpdateResult.NotFound, null);

        // Проверка версии (консистентность)
        if (dto.Version.HasValue && dto.Version.Value != p.Version)
            return (UpdateResult.Conflict, null);

        p.FirstName = dto.FirstName ?? p.FirstName;
        p.LastName = dto.LastName ?? p.LastName;
        p.Phone = dto.Phone ?? p.Phone;
        p.Speciality = dto.Speciality ?? p.Speciality;
        p.PlaceOfWork = dto.PlaceOfWork ?? p.PlaceOfWork;
        p.Email = dto.Email ?? p.Email;
        p.IsActive = dto.IsActive ?? p.IsActive;
        p.UpdatedAt = DateTime.UtcNow;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            return (UpdateResult.Conflict, null);
        }

        _cache.Remove(CacheKeys.ById(id));
        return (UpdateResult.Ok, p);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var p = await _db.Practitioners.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        if (p is null) return false;

        p.IsDeleted = true;         // soft delete
        p.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        _cache.Remove(CacheKeys.ById(id));
        return true;
    }
}