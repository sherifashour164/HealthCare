using HealthCare.DAL.Models;

namespace HealthCare.BLL.Interfaces
{
    public interface IAppointmentRepository : IGenericRepository<Appointment>
    {
        Task<IEnumerable<Appointment>> GetAllWithDetailsAsync();
        Task<Appointment?> GetWithDetailsAsync(int id);
    }
}
