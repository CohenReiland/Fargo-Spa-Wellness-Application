using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FargoSpaCompany.Models
{
    public class Appointment
    {
        public int ID { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        [StringLength(5)]
        [RegularExpression(@"^([0-1][0-9]|2[0-3]):[0-5][0-9]$", ErrorMessage = "Start time must be in HH:mm format")]
        public string Start_Time { get; set; }

        [Required]
        [StringLength(5)]
        [RegularExpression(@"^([0-1][0-9]|2[0-3]):[0-5][0-9]$", ErrorMessage = "End time must be in HH:mm format")]
        public string End_Time { get; set; }

        [StringLength(50)]
        public string Status { get; set; } = "Scheduled";

        [StringLength(500)]
        public string? Notes { get; set; }

        [Required]
        [ForeignKey("User")]
        public int User_ID { get; set; }

        public virtual User User { get; set; }

        [Required]
        [ForeignKey("Employee")]
        public int Employee_ID { get; set; }

        public virtual Employee Employee { get; set; }

        [Required]
        [ForeignKey("Service")]
        public int Service_ID { get; set; }

        public virtual Service Service { get; set; }
    }
}
