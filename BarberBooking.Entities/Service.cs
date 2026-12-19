using System;
using System.Collections.Generic;

namespace BarberBooking.Entities
{
    public class Service : BaseClass
    {
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public decimal Price { get; set; }
        public int DurationMinutes { get; set; }
        public bool IsActive { get; set; } = true;

        public List<BarberService> BarberServices { get; set; } = new();
        public List<Appointment> Appointments { get; set; } = new();
    }
}
