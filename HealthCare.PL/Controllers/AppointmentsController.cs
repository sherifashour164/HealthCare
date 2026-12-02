using HealthCare.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace HealthCare.PL.Controllers
{
    public class AppointmentsController : Controller
    {
        private const int PageSize = 10;
        private readonly IAppointmentService _appointmentService;
        private readonly IPatientService _patientService;
        private readonly IDoctorService _doctorService;

        public AppointmentsController(IAppointmentService appointmentService, IPatientService patientService, IDoctorService doctorService)
        {
            _appointmentService = appointmentService;
            _patientService = patientService;
            _doctorService = doctorService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int pageIndex = 1)
        {
            var result = await _appointmentService.GetAllAsync(pageIndex, PageSize);

            if (!result.Successeded || result.Data is null)
                return Problem(result.Error);

            return View(result.Data);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await LoadListsAsync();
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Appointment appointment)
        {
            if (ModelState.IsValid)
            {
                var result = await _appointmentService.CreateAsync(appointment);

                if (result.Successeded)
                    return RedirectToAction(nameof(Index));

                ModelState.AddModelError(string.Empty, result.Error!);
            }

            await LoadListsAsync(appointment);
            return View(appointment);
        }

        public async Task<IActionResult> Details(int? id)
            => await HandlerAsync(id, nameof(Details));

        public async Task<IActionResult> Edit(int? id)
            => await HandlerAsync(id, nameof(Edit), loadLists: true);

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, Appointment appointment)
        {
            if (id != appointment.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                var result = await _appointmentService.UpdateAsync(appointment);

                if (!result.Successeded)
                    ModelState.AddModelError(string.Empty, result.Error!);
                else
                    return RedirectToAction(nameof(Index));
            }

            await LoadListsAsync(appointment);
            return View(appointment);
        }

        public async Task<IActionResult> Delete(int? id)
            => await HandlerAsync(id, nameof(Delete));

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> ConfirmDelete(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _appointmentService.DeleteAsync(id.Value);
            if (!result.Successeded || result.Data is null)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult> HandlerAsync(int? id, string viewName, bool loadLists = false)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _appointmentService.GetByIdAsync(id.Value);

            if (!result.Successeded || result.Data is null)
                return NotFound();
            if (loadLists) await LoadListsAsync(result.Data);

            return View(viewName, result.Data);
        }

        private async Task LoadListsAsync(Appointment? appointment = null)
        {
            var patients = (await _patientService.ListAsync()).Data ?? new List<Patient>();
            var doctors = (await _doctorService.ListAsync()).Data ?? new List<Doctor>();

            ViewBag.Patients = new SelectList(patients, nameof(Patient.Id), nameof(Patient.Name), appointment?.PatientId);
            ViewBag.Doctors = new SelectList(
                doctors.Select(d => new { d.Id, Text = $"{d.Name} ({d.Specialization})" }),
                "Id", "Text", appointment?.DoctorId);
        }
    }
}
