using HealthCare.BLL.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.PL.Controllers
{
    public class DoctorsController : Controller
    {
        private const int PageSize = 10;
        private readonly IDoctorService _doctorService;

        public DoctorsController(IDoctorService doctorService)
        {
            _doctorService = doctorService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int pageIndex = 1)
        {
            var result = await _doctorService.GetAllAsync(pageIndex, PageSize);

            if (!result.Successeded || result.Data is null)
                return Problem(result.Error);

            return View(result.Data);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Doctor doctor)
        {
            if (ModelState.IsValid)
            {
                var result = await _doctorService.CreateAsync(doctor);

                if (result.Successeded)
                    return RedirectToAction(nameof(Index));

                ModelState.AddModelError(string.Empty, result.Error!);
            }

            return View(doctor);
        }

        public async Task<IActionResult> Details(int? id)
            => await HandlerAsync(id, nameof(Details));

        public async Task<IActionResult> Edit(int? id)
            => await HandlerAsync(id, nameof(Edit), loadLists: true);

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, Doctor doctor)
        {
            if (id != doctor.Id)
                return BadRequest();

            if (ModelState.IsValid)
            {
                var result = await _doctorService.UpdateAsync(doctor);

                if (!result.Successeded)
                    ModelState.AddModelError(string.Empty, result.Error!);
                else
                    return RedirectToAction(nameof(Index));
            }

            return View(doctor);
        }

        public async Task<IActionResult> Delete(int? id)
            => await HandlerAsync(id, nameof(Delete));

        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> ConfirmDelete(int? id)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _doctorService.DeleteAsync(id.Value);
            if (!result.Successeded || result.Data is null)
                return NotFound();

            return RedirectToAction(nameof(Index));
        }

        private async Task<IActionResult> HandlerAsync(int? id, string viewName, bool loadLists = false)
        {
            if (!id.HasValue)
                return BadRequest();

            var result = await _doctorService.GetByIdAsync(id.Value);

            if (!result.Successeded || result.Data is null)
                return NotFound();

            return View(viewName, result.Data);
        }
    }
}
