# Health Care System (ASP.NET Core MVC)

Patients, Doctors and Appointments. Patient <-> Doctor is Many-to-Many through Appointment.

Layers: HealthCare.DAL (models, DbContext, migrations), HealthCare.BLL (repositories, unit of work, services), HealthCare.PL (controllers, views).

Run:
1. Edit the connection string in HealthCare.PL/appsettings.json if needed (default: local SQL Server).
2. `dotnet ef database update -p HealthCare.DAL -s HealthCare.PL`
3. `dotnet run --project HealthCare.PL`
