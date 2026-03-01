using Microsoft.EntityFrameworkCore;
using FitnessClub.DAL.Entities;

namespace FitnessClub.DAL
{
    public class FitnessDbContext : DbContext
    {
        public FitnessDbContext(DbContextOptions<FitnessDbContext> options) : base(options) { }

        public DbSet<Client> Clients { get; set; }
        public DbSet<ClubLocation> ClubLocations { get; set; }
        public DbSet<Membership> Memberships { get; set; }
        public DbSet<ClassSchedule> ClassSchedules { get; set; }
        public DbSet<Visit> Visits { get; set; }
        public DbSet<Reservation> Reservations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Configure relationships if needed
            modelBuilder.Entity<Membership>()
                .HasOne(m => m.HomeLocation)
                .WithMany()
                .HasForeignKey(m => m.HomeLocationId)
                .IsRequired(false);  // For network memberships
        }
    }
}