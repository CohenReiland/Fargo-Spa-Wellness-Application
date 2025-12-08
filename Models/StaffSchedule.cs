using System.ComponentModel.DataAnnotations;

namespace FargoSpaCompany.Models

{
    public class StaffSchedule
{

        public int ID { get; set; }

        [Required]
        public int EmployeeID { get; set; }

        public Employee Employee { get; set; }

        [Required]
        public TimeSpan Start_Time { get; set; }

        [Required]
        public TimeSpan End_Time { get; set; }

        [Required]
        public string Day {  get; set; }

}
}
