using System;

namespace BarberBooking.Entities
{
    public class Appointment : BaseClass
    {
        public DateTimeOffset StartTime { get; set; }
        public DateTimeOffset EndTime { get; set; }
        public decimal TotalPrice { get; set; }
        public string Status { get; set; } = string.Empty;
        public string? Comment { get; set; }

        public User Client { get; set; } = null!;
        public Barber Barber { get; set; } = null!;
        public Service Service { get; set; } = null!;
        public Review? Review { get; set; }
    }
}
