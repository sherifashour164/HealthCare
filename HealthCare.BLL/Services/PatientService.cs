using HealthCare.BLL.Interfaces;
using HealthCare.BLL.Models;
using HealthCare.DAL.Models;

namespace HealthCare.BLL.Services
{
    public class PatientService : IPatientService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PatientService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Patient>> CreateAsync(Patient entity)
        {
            await _unitOfWork.Patients.CreateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return Result<Patient>.Success(entity);
        }

        public async Task<Result<Patient>> DeleteAsync(int id)
        {
            var result = await GetByIdAsync(id);

            if (!result.Successeded || result.Data is null)
                return result;

            _unitOfWork.Patients.Delete(result.Data);
            await _unitOfWork.SaveChangesAsync();
            return result;
        }

        public async Task<Result<PaginatedList<Patient>>> GetAllAsync(int pageIndex, int pageSize)
        {
            var items = await _unitOfWork.Patients.GetAllAsync();
            return Result<PaginatedList<Patient>>.Success(PaginatedList<Patient>.Create(items, pageIndex, pageSize));
        }

        public async Task<Result<List<Patient>>> ListAsync()
        {
            var items = await _unitOfWork.Patients.GetAllAsync();
            return Result<List<Patient>>.Success(items.ToList());
        }

        public async Task<Result<Patient>> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.Patients.GetWithAppointmentsAsync(id);

            return entity is null ? Result<Patient>.Failure("Patient is not found.") : Result<Patient>.Success(entity);
        }

        public async Task<Result<Patient>> UpdateAsync(Patient entity)
        {
            _unitOfWork.Patients.Update(entity);
            await _unitOfWork.SaveChangesAsync();
            return Result<Patient>.Success(entity);
        }
    }
}
