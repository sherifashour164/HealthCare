using System.ComponentModel.DataAnnotations;

namespace HealthCare.DAL.Models
{
    public class Patient : BaseEntity
    {
        [Required(ErrorMessage = "Name is Required!")]
        public string Name { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime DateOfBirth { get; set; }

        // Many-to-Many with Doctor (through Appointment)
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<Doctor> Doctors { get; set; } = new List<Doctor>();
    }
}
