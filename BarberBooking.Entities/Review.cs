using System;

namespace BarberBooking.Entities
{
    public class Review : BaseClass
    {
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public DateTimeOffset CreatedAt { get; set; }

        public Appointment Appointment { get; set; } = null!;
        public User Client { get; set; } = null!;
        public Barber Barber { get; set; } = null!;
    }
}
