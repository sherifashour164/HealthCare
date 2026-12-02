using HealthCare.BLL.Models;
using HealthCare.DAL.Models;

namespace HealthCare.BLL.Interfaces
{
    public interface IAppointmentService
    {
        Task<Result<PaginatedList<Appointment>>> GetAllAsync(int pageIndex, int pageSize);
        Task<Result<List<Appointment>>> ListAsync();
        Task<Result<Appointment>> GetByIdAsync(int id);
        Task<Result<Appointment>> CreateAsync(Appointment entity);
        Task<Result<Appointment>> UpdateAsync(Appointment entity);
        Task<Result<Appointment>> DeleteAsync(int id);
    }
}
