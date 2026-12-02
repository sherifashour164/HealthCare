using HealthCare.BLL.Interfaces;
using HealthCare.BLL.Models;
using HealthCare.DAL.Models;

namespace HealthCare.BLL.Services
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AppointmentService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<Appointment>> CreateAsync(Appointment entity)
        {
            if (entity.AppointmentDate == default)
                return Result<Appointment>.Failure("Appointment date is required.");

            if (await _unitOfWork.Patients.GetAsync(entity.PatientId) is null)
                return Result<Appointment>.Failure("Patient is not found.");

            if (await _unitOfWork.Doctors.GetAsync(entity.DoctorId) is null)
                return Result<Appointment>.Failure("Doctor is not found.");

            await _unitOfWork.Appointments.CreateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            return Result<Appointment>.Success(entity);
        }

        public async Task<Result<Appointment>> DeleteAsync(int id)
        {
            var result = await GetByIdAsync(id);

            if (!result.Successeded || result.Data is null)
                return result;

            _unitOfWork.Appointments.Delete(result.Data);
            await _unitOfWork.SaveChangesAsync();
            return result;
        }

        public async Task<Result<PaginatedList<Appointment>>> GetAllAsync(int pageIndex, int pageSize)
        {
            var items = await _unitOfWork.Appointments.GetAllWithDetailsAsync();
            return Result<PaginatedList<Appointment>>.Success(PaginatedList<Appointment>.Create(items, pageIndex, pageSize));
        }

        public async Task<Result<List<Appointment>>> ListAsync()
        {
            var items = await _unitOfWork.Appointments.GetAllWithDetailsAsync();
            return Result<List<Appointment>>.Success(items.ToList());
        }

        public async Task<Result<Appointment>> GetByIdAsync(int id)
        {
            var entity = await _unitOfWork.Appointments.GetWithDetailsAsync(id);

            return entity is null ? Result<Appointment>.Failure("Appointment is not found.") : Result<Appointment>.Success(entity);
        }

        public async Task<Result<Appointment>> UpdateAsync(Appointment entity)
        {
            if (entity.AppointmentDate == default)
                return Result<Appointment>.Failure("Appointment date is required.");

            if (await _unitOfWork.Patients.GetAsync(entity.PatientId) is null)
                return Result<Appointment>.Failure("Patient is not found.");

            if (await _unitOfWork.Doctors.GetAsync(entity.DoctorId) is null)
                return Result<Appointment>.Failure("Doctor is not found.");

            _unitOfWork.Appointments.Update(entity);
            await _unitOfWork.SaveChangesAsync();
            return Result<Appointment>.Success(entity);
        }
    }
}
