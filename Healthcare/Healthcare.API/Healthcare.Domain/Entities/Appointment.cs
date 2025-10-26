using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Healthcare.Domain.Entities
{
    public class Appointment
    {
        public int Id { get; set; }
        public int DoctorId { get; set; }
        public DateTime Start { get; set; }
        public TimeSpan Duration { get; set; }
        public string PatientName { get; set; } = string.Empty;

        public Doctor? Doctor { get; set; }
        public DateTime End => Start + Duration;
    }
}
