using System;
using System.Collections.Generic;

namespace BarberBooking.Entities
{
    public class User : BaseClass
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; }

        public Barber? BarberProfile { get; set; }
        public List<Appointment> Appointments { get; set; } = new();
        public List<Review> Reviews { get; set; } = new();
    }
}
