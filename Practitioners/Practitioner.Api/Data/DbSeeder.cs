// Data/DbSeeder.cs
using Microsoft.EntityFrameworkCore;
using Practitioners.Api.Models;
using Practitioners.Data;

namespace Practitioners.Api.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        if (await db.Practitioners.AnyAsync()) return;

        db.Practitioners.AddRange(
            new Practitioner { FirstName = "Иван", LastName = "Иванов", Phone = "+79001112233", Speciality = "Терапевт", PlaceOfWork = "ГКБ №1", Email = "ivanov@clinic.ru" },
            new Practitioner { FirstName = "Пётр", LastName = "Петров", Phone = "+79002223344", Speciality = "Хирург", PlaceOfWork = "ГКБ №2", Email = "petrov@clinic.ru" },
            new Practitioner { FirstName = "Анна", LastName = "Сидорова", Phone = "+79003334455", Speciality = "Кардиолог", PlaceOfWork = "Клиника X", Email = "sidorova@clinic.ru" },
            new Practitioner { FirstName = "Олег", LastName = "Кузнецов", Phone = "+79004445566", Speciality = "Невролог", PlaceOfWork = "ГКБ №5", Email = "kuznetsov@clinic.ru", IsActive = false },
            new Practitioner { FirstName = "Мария", LastName = "Смирнова", Phone = "+79005556677", Speciality = "Педиатр", PlaceOfWork = "ДГКБ №3", Email = "smirnova@clinic.ru" }
        );
        await db.SaveChangesAsync();
    }
}