using System.ComponentModel.DataAnnotations;

namespace FargoSpaCompany.Models
{
    public class Employee : User
    {
        public Employee()
        {
            Role = "Staff";
        }

        [Required]
        [StringLength(50)]
        public string? Job_Title { get; set; }

        [Range(0, double.MaxValue)]
        public decimal Salary { get; set; }

        [StringLength(500)]
        public string? Personal_Bio { get; set; }

        [StringLength(50)]
        public string? Specialty { get; set; }
        
    }
}
