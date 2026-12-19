using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DemoCURD.Models
{
    [Table("Patient")]
    public class Patient
    {
        [Key]
        public int PatientId { get; set; }
        [Required(ErrorMessage = "Patients name required")]

        public string PatientName { get; set; } = string.Empty;
        [Required]
        public string Gender { get; set; }
        [EmailAddress(ErrorMessage ="Enter valid email")]
        public string EmailAddress { get; set; }
    }
}
