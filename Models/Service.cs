using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace FargoSpaCompany.Models
{
    public class Service
    {

        public int ID { get; set; }

        [Required]
        [StringLength(50)]
        public string? Name { get; set; }

        [Required]
        public string? Description { get; set; }

        //Duration in minutes Ex: 60 = 1 Hour
        [Required]
        public int Duration { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        [Column(TypeName = "decimal(18, 2)")]
        public decimal Cost { get; set; }

    }
}
