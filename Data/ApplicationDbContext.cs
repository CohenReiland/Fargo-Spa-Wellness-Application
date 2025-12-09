using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace FargoSpaCompany.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : IdentityDbContext<ApplicationUser>(options)
    {
    	public DbSet<FargoSpaCompany.Models.Service> Services { get; set; } = default!;
		public DbSet<FargoSpaCompany.Models.User> DomainUsers { get; set; } = default!; // named DomainUsers to avoid Identity confusion
		public DbSet<FargoSpaCompany.Models.Employee> Employees { get; set; } = default!;
		public DbSet<FargoSpaCompany.Models.StaffSchedule> StaffSchedules { get; set; } = default!;
		public DbSet<FargoSpaCompany.Models.Appointment> Appointments { get; set; } = default!;
    }
}
