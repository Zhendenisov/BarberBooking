using System;
using System.Collections.Generic;

namespace BarberBooking.Entities
{
    public class Barber : BaseClass
    {
        public string Specialization { get; set; } = string.Empty;
        public int ExperienceYears { get; set; }
        public string WorkDayStart { get; set; } = string.Empty;
        public string WorkDayEnd { get; set; } = string.Empty;
        public bool IsActive { get; set; } = true;

        public User User { get; set; } = null!;
        public List<BarberService> BarberServices { get; set; } = new();
        public List<Appointment> Appointments { get; set; } = new();
        public List<Review> Reviews { get; set; } = new();
    }
}
