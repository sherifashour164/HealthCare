using HealthCare.DAL.Models;

namespace HealthCare.BLL.Interfaces
{
    public interface IDoctorRepository : IGenericRepository<Doctor>
    {
        Task<Doctor?> GetWithAppointmentsAsync(int id);
    }
}
