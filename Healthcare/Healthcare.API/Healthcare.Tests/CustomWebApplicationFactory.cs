using Healthcare.Infrastructure.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

public sealed class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureServices(services =>
        {
            using var sp = services.BuildServiceProvider();
            using var scope = sp.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

            db.Database.EnsureDeleted();
            db.Database.EnsureCreated();

            // Seed: a doctor + one 10:00–10:30 appointment
            var doc = new Healthcare.Domain.Entities.Doctor
            {
                FullName = "Dr Test",
                Department = "General"
            };
            db.Doctors.Add(doc);
            db.SaveChanges();

            db.Appointments.Add(new Healthcare.Domain.Entities.Appointment
            {
                DoctorId = doc.Id,
                Start = DateTime.Today.AddHours(10),
                Duration = TimeSpan.FromMinutes(30),
                PatientName = "Existing"
            });
            db.SaveChanges();
        });
    }
}
