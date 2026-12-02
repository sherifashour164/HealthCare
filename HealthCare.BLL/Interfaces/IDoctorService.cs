using HealthCare.BLL.Models;
using HealthCare.DAL.Models;

namespace HealthCare.BLL.Interfaces
{
    public interface IDoctorService
    {
        Task<Result<PaginatedList<Doctor>>> GetAllAsync(int pageIndex, int pageSize);
        Task<Result<List<Doctor>>> ListAsync();
        Task<Result<Doctor>> GetByIdAsync(int id);
        Task<Result<Doctor>> CreateAsync(Doctor entity);
        Task<Result<Doctor>> UpdateAsync(Doctor entity);
        Task<Result<Doctor>> DeleteAsync(int id);
    }
}
