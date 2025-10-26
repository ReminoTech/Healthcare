using Healthcare.Domain.Entities;
using Healthcare.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Healthcare.Infrastructure.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        await db.Database.MigrateAsync();

        if (!await db.Doctors.AnyAsync())
        {
            db.Doctors.AddRange(
                new Doctor { FullName = "Dr. N. Khumalo", Department = "General" },
                new Doctor { FullName = "Dr. P. Naidoo", Department = "Cardiology" }
            );
            await db.SaveChangesAsync();
        }

        if (!await db.Appointments.AnyAsync())
        {
            var doc = await db.Doctors.FirstAsync();
            db.Appointments.AddRange(
                new Appointment { DoctorId = doc.Id, Start = DateTime.Today.AddHours(9), Duration = TimeSpan.FromMinutes(30), PatientName = "Lerato M." },
                new Appointment { DoctorId = doc.Id, Start = DateTime.Today.AddHours(10), Duration = TimeSpan.FromMinutes(30), PatientName = "Thabo K." }
            );
            await db.SaveChangesAsync();
        }
    }
}
