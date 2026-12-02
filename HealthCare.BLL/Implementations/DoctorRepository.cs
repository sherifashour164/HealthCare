using HealthCare.BLL.Interfaces;
using HealthCare.DAL.Data;
using HealthCare.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.BLL.Implementations
{
    public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public DoctorRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Doctor?> GetWithAppointmentsAsync(int id)
            => await _dbContext.Doctors
                .Include(d => d.Appointments).ThenInclude(a => a.Patient)
                .FirstOrDefaultAsync(d => d.Id == id);
    }
}
