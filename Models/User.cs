using System.ComponentModel.DataAnnotations;

namespace FargoSpaCompany.Models
{
    public class User
    {
        public int ID { get; set; }

        // Link to Identity user
        public string? IdentityUserId { get; set; }

        [Required]
        [StringLength(50)]
        public string? Username { get; set; }

        // Remove Password - Identity handles this now
        // [Required]
        // [StringLength(50)]
        // public string? Password { get; set; }

        [Required]
        [StringLength(35)]
        public string? First_Name { get; set; }

        [Required]
        [StringLength(35)]
        public string? Last_Name { get; set; }

        [Required]
        public string Role { get; set; } = "Registered";  // Changed default from Guest to Registered
    }
}