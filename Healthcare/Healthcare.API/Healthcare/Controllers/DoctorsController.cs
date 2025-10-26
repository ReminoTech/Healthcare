using Healthcare.Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Healthcare.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DoctorsController : ControllerBase
{
    private readonly AppDbContext _db;
    public DoctorsController(AppDbContext db) => _db = db;

    // GET /api/doctors/{id}/schedule?date=2025-10-08
    [HttpGet("{id:int}/schedule")]
    public async Task<IActionResult> GetSchedule(int id, [FromQuery] DateTime date)
    {
        var next = date.Date.AddDays(1);
        var doctor = await _db.Doctors.AsNoTracking().FirstOrDefaultAsync(d => d.Id == id);
        if (doctor is null) return NotFound("Doctor not found.");

        var slots = await _db.Appointments
            .AsNoTracking()
            .Where(a => a.DoctorId == id && a.Start >= date.Date && a.Start < next)
            .OrderBy(a => a.Start)
            .Select(a => new {
                a.Id,
                a.Start,
                End = a.Start + a.Duration,
                a.PatientName
            })
            .ToListAsync();

        return Ok(new
        {
            Doctor = doctor.FullName,
            Date = date.Date,
            Appointments = slots
        });
    }
}
