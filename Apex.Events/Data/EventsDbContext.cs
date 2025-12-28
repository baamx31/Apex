using Apex.Events.Models;
using Microsoft.EntityFrameworkCore;

namespace Apex.Events.Data
{
    public class EventsDbContext : DbContext
    {
        public EventsDbContext(DbContextOptions<EventsDbContext> options) : base(options) { }

        // Core tables
        public DbSet<EventPost> Events { get; set; } = null!;
        public DbSet<EventType> EventTypes { get; set; } = null!;
        public DbSet<Guest> Guests { get; set; } = null!;
        public DbSet<GuestBooking> GuestBookings { get; set; } = null!;

        // Staff tables
        public DbSet<Staff> Staff { get; set; } = null!;
        public DbSet<EventStaff> EventStaff { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // GuestBooking
            modelBuilder.Entity<GuestBooking>()
                .HasKey(gb => gb.Id);

            // EventStaff composite key
            modelBuilder.Entity<EventStaff>()
                .HasKey(es => new { es.EventId, es.StaffId });

            modelBuilder.Entity<EventStaff>()
                .HasOne(es => es.Event)
                .WithMany(e => e.EventStaffs)
                .HasForeignKey(es => es.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<EventStaff>()
                .HasOne(es => es.Staff)
                .WithMany(s => s.EventStaffs)
                .HasForeignKey(es => es.StaffId)
                .OnDelete(DeleteBehavior.Cascade);

            // Seed EventTypes
            modelBuilder.Entity<EventType>().HasData(
                new EventType { Id = "CON", Name = "Conference" },
                new EventType { Id = "MET", Name = "Meeting" },
                new EventType { Id = "PTY", Name = "Party" },
                new EventType { Id = "WED", Name = "Wedding" }
            );
        }
    }
}
