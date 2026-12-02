using HealthCare.BLL.Models;
using HealthCare.DAL.Models;

namespace HealthCare.BLL.Interfaces
{
    public interface IPatientService
    {
        Task<Result<PaginatedList<Patient>>> GetAllAsync(int pageIndex, int pageSize);
        Task<Result<List<Patient>>> ListAsync();
        Task<Result<Patient>> GetByIdAsync(int id);
        Task<Result<Patient>> CreateAsync(Patient entity);
        Task<Result<Patient>> UpdateAsync(Patient entity);
        Task<Result<Patient>> DeleteAsync(int id);
    }
}
