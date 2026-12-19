using System;
using BarberBooking.Entities;
using Microsoft.EntityFrameworkCore;

namespace BarberBooking.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Barber> Barbers { get; set; }
        public DbSet<Service> Services { get; set; }
        public DbSet<BarberService> BarberServices { get; set; }
        public DbSet<Appointment> Appointments { get; set; }
        public DbSet<Review> Reviews { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>(e =>
            {
                e.ToTable("User");

                e.Property(x => x.FullName).IsRequired().HasMaxLength(150);
                e.Property(x => x.Email).IsRequired().HasMaxLength(256);
                e.Property(x => x.Phone).IsRequired().HasMaxLength(30);
                e.Property(x => x.PasswordHash).IsRequired().HasMaxLength(255);
                e.Property(x => x.Role).IsRequired().HasMaxLength(30);
                e.Property(x => x.CreatedAt).IsRequired();

                e.HasIndex(x => x.Email).IsUnique();
            });

            modelBuilder.Entity<Barber>(e =>
            {
                e.ToTable("Barber");

                e.Property(x => x.Specialization).IsRequired().HasMaxLength(100);
                e.Property(x => x.ExperienceYears).IsRequired();
                e.Property(x => x.WorkDayStart).IsRequired().HasMaxLength(10);
                e.Property(x => x.WorkDayEnd).IsRequired().HasMaxLength(10);
                e.Property(x => x.IsActive).IsRequired();

                e.HasOne(b => b.User)
                 .WithOne(u => u.BarberProfile)
                 .HasForeignKey<Barber>("UserID")
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex("UserID").IsUnique();
            });

            modelBuilder.Entity<Service>(e =>
            {
                e.ToTable("Service");

                e.Property(x => x.Title).IsRequired().HasMaxLength(150);
                e.Property(x => x.Description).HasMaxLength(500);
                e.Property(x => x.Price).IsRequired().HasPrecision(10, 2);
                e.Property(x => x.DurationMinutes).IsRequired();
                e.Property(x => x.IsActive).IsRequired();
            });

            modelBuilder.Entity<BarberService>(e =>
            {
                e.ToTable("BarberService");

                e.Property<Guid>("BarberID");
                e.Property<Guid>("ServiceID");
                e.HasKey("BarberID", "ServiceID");

                e.HasOne(x => x.Barber)
                 .WithMany(b => b.BarberServices)
                 .HasForeignKey("BarberID")
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasOne(x => x.Service)
                 .WithMany(s => s.BarberServices)
                 .HasForeignKey("ServiceID")
                 .OnDelete(DeleteBehavior.Cascade);

                e.HasIndex("ServiceID");
            });

            modelBuilder.Entity<Appointment>(e =>
            {
                e.ToTable("Appointment");

                e.Property(x => x.StartTime).IsRequired();
                e.Property(x => x.EndTime).IsRequired();
                e.Property(x => x.TotalPrice).IsRequired().HasPrecision(10, 2);
                e.Property(x => x.Status).IsRequired().HasMaxLength(30);
                e.Property(x => x.Comment).HasMaxLength(500);

                e.HasOne(a => a.Client)
                 .WithMany(u => u.Appointments)
                 .HasForeignKey("ClientID")
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(a => a.Barber)
                 .WithMany(b => b.Appointments)
                 .HasForeignKey("BarberID")
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(a => a.Service)
                 .WithMany(s => s.Appointments)
                 .HasForeignKey("ServiceID")
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex("ClientID");
                e.HasIndex("BarberID");
                e.HasIndex("ServiceID");
                e.HasIndex(a => a.StartTime);
            });

            modelBuilder.Entity<Review>(e =>
            {
                e.ToTable("Review");

                e.Property(x => x.Rating).IsRequired();
                e.Property(x => x.Comment).HasMaxLength(500);
                e.Property(x => x.CreatedAt).IsRequired();

                e.HasOne(r => r.Appointment)
                 .WithOne(a => a.Review)
                 .HasForeignKey<Review>("AppointmentID")
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(r => r.Client)
                 .WithMany(u => u.Reviews)
                 .HasForeignKey("ClientID")
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasOne(r => r.Barber)
                 .WithMany(b => b.Reviews)
                 .HasForeignKey("BarberID")
                 .IsRequired()
                 .OnDelete(DeleteBehavior.Restrict);

                e.HasIndex("AppointmentID").IsUnique();
                e.HasIndex("ClientID");
                e.HasIndex("BarberID");
            });
        }
    }
}
