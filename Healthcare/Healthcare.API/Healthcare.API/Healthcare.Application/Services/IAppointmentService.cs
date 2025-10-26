using Healthcare.Application.DTOs;

namespace Healthcare.Application.Services;

public interface IAppointmentService
{
    Task<IReadOnlyList<AppointmentDto>> GetAllAsync();
    Task<AppointmentDto?> GetAsync(int id);
    Task<int> CreateAsync(AppointmentDto dto);
    Task<bool> UpdateAsync(int id, AppointmentDto dto);
    Task<bool> DeleteAsync(int id);
}
