using HealthCare.BLL.Implementations;
using HealthCare.BLL.Interfaces;
using HealthCare.BLL.Services;
using HealthCare.DAL.Data;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.PL.Extensions
{
    public static class ApplicationServiceExtension
    {
        public static IServiceCollection AddServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddControllersWithViews();

            services.AddDbContext<ApplicationDbContext>(options =>
            {
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
            });

            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<IPatientService, PatientService>();
            services.AddScoped<IDoctorService, DoctorService>();
            services.AddScoped<IAppointmentService, AppointmentService>();

            return services;
        }
    }
}
