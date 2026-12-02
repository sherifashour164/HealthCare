using HealthCare.BLL.Interfaces;
using HealthCare.DAL.Data;
using HealthCare.DAL.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.BLL.Implementations
{
    public class PatientRepository : GenericRepository<Patient>, IPatientRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public PatientRepository(ApplicationDbContext dbContext) : base(dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<Patient?> GetWithAppointmentsAsync(int id)
            => await _dbContext.Patients
                .Include(p => p.Appointments).ThenInclude(a => a.Doctor)
                .FirstOrDefaultAsync(p => p.Id == id);
    }
}
