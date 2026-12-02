using HealthCare.BLL.Interfaces;
using HealthCare.BLL.Models;
using HealthCare.DAL.Models;

namespace HealthCare.BLL.Services
{
    public class DoctorService : IDoctorService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DoctorService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Doctor>> CreateAsync(Doctor entity)
        {
            await _unitOfWork.Doctors.CreateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return Result<Doctor>.Success(entity);
        }

        public async Task<Result<Doctor>> DeleteAsync(int id)
        {
            var result = await GetByIdAsync(id);

            if (!result.Successeded || result.Data is null)
                return result;

            _unitOfWork.Doctors.Delete(result.Data);
            await _unitOfWork.SaveChangesAsync();
            return result;
        }

        public async Task<Result<PaginatedList<Doctor>>> GetAllAsync(int pageIndex, int pageSize)
        {
            var items = await _unitOfWork.Doctors.GetAllAsync();
            return Result<PaginatedList<Doctor>>.Success(PaginatedList<Doctor>.Create(items, pageIndex, pageSize));
        }

        public async Task<Result<List<Doctor>>> ListAsync()
        {
            var items = await _unitOfWork.Doctors.GetAllAsync();
            return Result<List<Doctor>>.Success(items.ToList());
        }

        public async Task<Result<Doctor>> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.Doctors.GetWithAppointmentsAsync(id);

            return entity is null ? Result<Doctor>.Failure("Doctor is not found.") : Result<Doctor>.Success(entity);
        }

        public async Task<Result<Doctor>> UpdateAsync(Doctor entity)
        {
            _unitOfWork.Doctors.Update(entity);
            await _unitOfWork.SaveChangesAsync();
            return Result<Doctor>.Success(entity);
        }
    }
}
