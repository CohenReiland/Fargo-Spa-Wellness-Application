using FargoSpaCompany.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace FargoSpaCompany.Data
{
    public static class DbInitializer
    {
        public static async Task InitializeAsync(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            // Make sure database is created
            await context.Database.MigrateAsync();

            // Check if we already have users - if so, don't seed again
            if (userManager.Users.Any())
            {
                return;
            }

            // ===========================================
            // CREATE IDENTITY USERS (for login)
            // ===========================================

            // 1. Registered User
            var registeredIdentity = new ApplicationUser
            {
                UserName = "registered@test.com",
                Email = "registered@test.com",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(registeredIdentity, "Test123!");

            // Create linked domain user
            var registeredUser = new User
            {
                IdentityUserId = registeredIdentity.Id,
                Username = "registered@test.com",
                First_Name = "John",
                Last_Name = "Customer",
                Role = "Registered"
            };
            context.DomainUsers.Add(registeredUser);

            // 2. Staff User
            var staffIdentity = new ApplicationUser
            {
                UserName = "staff@test.com",
                Email = "staff@test.com",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(staffIdentity, "Test123!");

            // Create linked staff employee
            var staffEmployee = new Employee
            {
                IdentityUserId = staffIdentity.Id,
                Username = "staff@test.com",
                First_Name = "Lisa",
                Last_Name = "Johnson",
                Role = "Staff",
                Job_Title = "Massage Therapist",
                Salary = 48000,
                Specialty = "Deep Tissue Massage",
                Personal_Bio = "10 years of experience in therapeutic massage."
            };
            context.Employees.Add(staffEmployee);

            // 3. Admin User
            var adminIdentity = new ApplicationUser
            {
                UserName = "admin@test.com",
                Email = "admin@test.com",
                EmailConfirmed = true
            };
            await userManager.CreateAsync(adminIdentity, "Test123!");

            // Create linked admin user
            var adminUser = new User
            {
                IdentityUserId = adminIdentity.Id,
                Username = "admin@test.com",
                First_Name = "Sarah",
                Last_Name = "Admin",
                Role = "Admin"
            };
            context.DomainUsers.Add(adminUser);

            // Save all users to database
            await context.SaveChangesAsync();

            // ===========================================
            // SEED SERVICES
            // ===========================================
            if (!context.Services.Any())
            {
                var services = new Service[]
                {
                    new Service
                    {
                        Name = "Swedish Massage",
                        Description = "A relaxing full-body massage using gentle, flowing strokes.",
                        Duration = 60,
                        Cost = 85.00m
                    },
                    new Service
                    {
                        Name = "Deep Tissue Massage",
                        Description = "Therapeutic massage targeting deeper muscle layers.",
                        Duration = 90,
                        Cost = 120.00m
                    },
                    new Service
                    {
                        Name = "Signature Facial",
                        Description = "Customized facial treatment for glowing skin.",
                        Duration = 60,
                        Cost = 95.00m
                    }
                };
                context.Services.AddRange(services);
                await context.SaveChangesAsync();
            }

            // ===========================================
            // SEED STAFF SCHEDULES
            // ===========================================
            var staff = await context.Employees.FirstOrDefaultAsync(e => e.Username == "staff@test.com");
            if (staff != null && !context.StaffSchedules.Any())
            {
                var schedules = new StaffSchedule[]
                {
                    new StaffSchedule { Employee_ID = staff.ID, Day = "Monday", Start_Time = "09:00", End_Time = "17:00" },
                    new StaffSchedule { Employee_ID = staff.ID, Day = "Tuesday", Start_Time = "09:00", End_Time = "17:00" },
                    new StaffSchedule { Employee_ID = staff.ID, Day = "Wednesday", Start_Time = "09:00", End_Time = "17:00" },
                    new StaffSchedule { Employee_ID = staff.ID, Day = "Thursday", Start_Time = "09:00", End_Time = "17:00" },
                    new StaffSchedule { Employee_ID = staff.ID, Day = "Friday", Start_Time = "09:00", End_Time = "17:00" }
                };
                context.StaffSchedules.AddRange(schedules);
                await context.SaveChangesAsync();
            }

            // ===========================================
            // SEED SAMPLE APPOINTMENT
            // ===========================================
            var registered = await context.DomainUsers.FirstOrDefaultAsync(u => u.Username == "registered@test.com");
            var swedishMassage = await context.Services.FirstOrDefaultAsync(s => s.Name == "Swedish Massage");

            if (registered != null && staff != null && swedishMassage != null && !context.Appointments.Any())
            {
                var appointment = new Appointment
                {
                    User_ID = registered.ID,
                    Employee_ID = staff.ID,
                    Service_ID = swedishMassage.ID,
                    Date = DateTime.Today.AddDays(2),
                    Start_Time = "10:00",
                    End_Time = "11:00",
                    Status = "Scheduled",
                    Notes = "First time client"
                };
                context.Appointments.Add(appointment);
                await context.SaveChangesAsync();
            }
        }
    }
}