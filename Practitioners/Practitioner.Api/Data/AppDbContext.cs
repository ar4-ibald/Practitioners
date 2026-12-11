// src/Practitioner.Data/AppDbContext.cs
using Microsoft.EntityFrameworkCore;
using Practitioners.Api.Models;
using System.Reflection.Emit;

namespace Practitioners.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Practitioner> Practitioners => Set<Practitioner>();

    protected override void OnModelCreating(ModelBuilder mb)
    {
        var e = mb.Entity<Practitioner>();

        e.HasKey(x => x.Id);

        // Идемпотентность: уникальный SourceEventId (NULL допускается многократно)
        e.HasIndex(x => x.SourceEventId)
            .IsUnique();
        //.HasFilter("\"SourceEventId\" IS NOT NULL");

        // Optimistic concurrency через системную колонку PostgreSQL xmin
        e.Property(x => x.Version)
            .IsRowVersion();
            //.HasColumnName("xmin")
            //.HasColumnType("xid");

        // Soft delete: по умолчанию фильтруем удалённых
        e.HasQueryFilter(x => !x.IsDeleted);

        // Индексы под фильтры
        e.HasIndex(x => new { x.LastName, x.FirstName });
        e.HasIndex(x => x.Speciality);
        e.HasIndex(x => x.IsActive);
    }
}