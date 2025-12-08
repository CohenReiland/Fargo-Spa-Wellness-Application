using System;
using System.ComponentModel.DataAnnotations;

namespace FargoSpaCompany.Models
{
    public class Appointment
{

        public int ID { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        public TimeSpan Start_Time { get; set; }

        [Required]
        public TimeSpan End_Time { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Scheduled";

        [StringLength(500)]
        public string? Notes { get; set; }

        // User Relationship

        [Required]
        public int User_ID { get; set; }

        public User User { get; set; }

        // Assigned Employee Relationship

        [Required]
        public int Employee_ID { get; set; }

        public Employee Employee { get; set; }

        // Service Relationship

        [Required]
        public int Service_ID { get; set; }

        public Service Service { get; set; }


}
}
