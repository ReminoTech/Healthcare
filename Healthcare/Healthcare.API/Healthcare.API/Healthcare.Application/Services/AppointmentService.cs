using Healthcare.Application.DTOs;
using Healthcare.Domain.Entities;
using Healthcare.Domain.Repositories;
using Healthcare.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Healthcare.Application.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IRepository<Appointment> _repo;
    private readonly IRepository<Doctor> _doctorRepo;

    public AppointmentService(IRepository<Appointment> repo, IRepository<Doctor> doctorRepo)
    {
        _repo = repo;
        _doctorRepo = doctorRepo;
    }

    public async Task<IReadOnlyList<AppointmentDto>> GetAllAsync()
    {
        var list = await _repo.ListAsync();
        return list.Select(a => new AppointmentDto(a.Id, a.DoctorId, a.Start, (int)a.Duration.TotalMinutes, a.PatientName)).ToList();
    }

    public async Task<AppointmentDto?> GetAsync(int id)
    {
        var a = await _repo.GetAsync(id);
        return a is null ? null : new AppointmentDto(a.Id, a.DoctorId, a.Start, (int)a.Duration.TotalMinutes, a.PatientName);
    }

    public async Task<int> CreateAsync(AppointmentDto dto)
    {
        var newEnd = dto.Start.AddMinutes(dto.DurationMinutes);
        var dayStart = dto.Start.Date;
        var dayEnd = dayStart.AddDays(1);

        // 1) Fetch only the records we need (server-translatable filter)
        var sameDay = await _repo.ListAsync(x =>
            x.DoctorId == dto.DoctorId &&
            x.Start >= dayStart &&
            x.Start < dayEnd
        );

        // 2) Do the non-translatable part in memory (LINQ to Objects)
        var overlaps = sameDay.Any(x =>
            x.Start < newEnd &&
            x.Start.Add(x.Duration) > dto.Start
        );

        if (overlaps)
            throw new InvalidOperationException("Time slot overlaps with an existing appointment.");

        var doc = await _doctorRepo.GetAsync(dto.DoctorId)
                  ?? throw new InvalidOperationException("Doctor not found.");

        var entity = new Appointment
        {
            DoctorId = doc.Id,
            Start = dto.Start,
            Duration = TimeSpan.FromMinutes(dto.DurationMinutes),
            PatientName = dto.PatientName
        };

        await _repo.AddAsync(entity);
        await _repo.SaveChangesAsync();
        return entity.Id;
    }
    public async Task<bool> UpdateAsync(int id, AppointmentDto dto)
    {
        var entity = await _repo.GetAsync(id);
        if (entity is null) return false;

        entity.DoctorId = dto.DoctorId;
        entity.Start = dto.Start;
        entity.Duration = TimeSpan.FromMinutes(dto.DurationMinutes);
        entity.PatientName = dto.PatientName;

        _repo.Update(entity);
        await _repo.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var entity = await _repo.GetAsync(id);
        if (entity is null) return false;
        _repo.Remove(entity);
        await _repo.SaveChangesAsync();
        return true;
    }
}
