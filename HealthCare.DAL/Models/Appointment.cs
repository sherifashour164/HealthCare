using System.ComponentModel.DataAnnotations;

namespace HealthCare.DAL.Models
{
    public class Appointment : BaseEntity
    {
        [Display(Name = "Patient")]
        public int PatientId { get; set; }
        public Patient? Patient { get; set; }

        [Display(Name = "Doctor")]
        public int DoctorId { get; set; }
        public Doctor? Doctor { get; set; }

        [DataType(DataType.DateTime)]
        [Display(Name = "Appointment Date")]
        public DateTime AppointmentDate { get; set; }
    }
}
