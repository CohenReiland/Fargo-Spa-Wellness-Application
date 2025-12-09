using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FargoSpaCompany.Models
{
    public class StaffSchedule
    {
        public int ID { get; set; }

        [Required]
        [ForeignKey("Employee")]
        public int Employee_ID { get; set; }

        public virtual Employee Employee { get; set; } = default!;

        [Required]
        [DataType(DataType.Time)]
        [StringLength(5)]
        [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$", ErrorMessage = "Start time must be in HH:mm format")]
        public string Start_Time { get; set; } = "";

        [Required]
        [DataType(DataType.Time)]
        [StringLength(5)]
        [RegularExpression(@"^([01]\d|2[0-3]):[0-5]\d$", ErrorMessage = "End time must be in HH:mm format")]
        public string End_Time { get; set; } = "";

        [Required]
        [StringLength(20)]
        public string Day { get; set; } = "";
    }
}
