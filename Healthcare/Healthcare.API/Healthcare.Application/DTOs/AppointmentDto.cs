using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Healthcare.Application.DTOs
{
    public record AppointmentDto(int Id, int DoctorId, DateTime Start, int DurationMinutes, string PatientName);
}
