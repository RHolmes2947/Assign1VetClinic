using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Assign1VetClinic.Data;
using Assign1VetClinic.Models;

namespace Assign1VetClinic.Controllers
{
    public class VetDoctorsController : Controller
    {
        private readonly VetClinicContext _context;

        public VetDoctorsController(VetClinicContext context)
        {
            _context = context;
        }

        // GET: VetDoctors
        public async Task<IActionResult> Index()
        {
            return View(await _context.VetDoctors.ToListAsync());
        }

        // GET: VetDoctors/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: VetDoctors/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Specialty")] VetDoctor doctor)
        {
            if (ModelState.IsValid)
            {
                _context.Add(doctor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(doctor);
        }

        // GET: VetDoctors/Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var doctor = await _context.VetDoctors.FindAsync(id);
            if (doctor == null) return NotFound();

            return View(doctor);
        }

        // POST: VetDoctors/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Specialty")] VetDoctor doctor)
        {
            if (id != doctor.Id) return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(doctor);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(doctor);
        }

        // GET: VetDoctors/Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var doctor = await _context.VetDoctors.FindAsync(id);
            if (doctor == null) return NotFound();

            return View(doctor);
        }

        // POST: VetDoctors/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var doctor = await _context.VetDoctors.FindAsync(id);
            _context.VetDoctors.Remove(doctor);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
