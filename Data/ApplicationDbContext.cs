using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using FargoSpaCompany.Models;

namespace FargoSpaCompany.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<Service> Services { get; set; } = default!;
        public DbSet<User> DomainUsers { get; set; } = default!; // named DomainUsers to avoid Identity confusion
        public DbSet<Employee> Employees { get; set; } = default!;
        public DbSet<StaffSchedule> StaffSchedules { get; set; } = default!;
        public DbSet<Appointment> Appointments { get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Avoid multiple cascade paths from DomainUsers -> Appointments / StaffSchedules
            modelBuilder.Entity<Appointment>(entity =>
            {
                entity.HasOne(a => a.User)
                      .WithMany()
                      .HasForeignKey(a => a.User_ID)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(a => a.Employee)
                      .WithMany()
                      .HasForeignKey(a => a.Employee_ID)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<StaffSchedule>(entity =>
            {
                entity.HasOne(s => s.Employee)
                      .WithMany()
                      .HasForeignKey(s => s.Employee_ID)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
