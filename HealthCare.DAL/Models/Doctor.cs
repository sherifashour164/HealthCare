using System.ComponentModel.DataAnnotations;

namespace HealthCare.DAL.Models
{
    public class Doctor : BaseEntity
    {
        [Required(ErrorMessage = "Name is Required!")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Specialization is Required!")]
        public string Specialization { get; set; } = string.Empty;

        // Many-to-Many with Patient (through Appointment)
        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public ICollection<Patient> Patients { get; set; } = new List<Patient>();
    }
}
