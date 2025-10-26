using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Healthcare.Domain.Entities
{
    public class Doctor
    {
        public int Id { get; set; }
        public string FullName {  get; set; } = string.Empty;
        public string Department { get; set; } = "General"; 
        public ICollection<Appointment> Appointments{get; set;} = new List<Appointment>();
    }
}
