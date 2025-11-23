using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Assign1VetClinic.Data;
using Assign1VetClinic.Models;

namespace Assign1VetClinic.Controllers
{
    public class PetsController : Controller
    {
        private readonly VetClinicContext _context;

        public PetsController(VetClinicContext context)
        {
            _context = context;
        }

        // GET: Pets
        public async Task<IActionResult> Index()
        {
            var pets = await _context.Pets
                .Include(p => p.VetDoctor)
                .ToListAsync();

            return View(pets);
        }

        // GET: Pets/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var pet = await _context.Pets
                .Include(p => p.VetDoctor)
                .Include(p => p.PetProfile)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (pet == null) return NotFound();

            return View(pet);
        }

        // GET: Pets/Create
        public IActionResult Create()
        {
            ViewBag.VetDoctorId = new SelectList(_context.VetDoctors, "Id", "Name");
            return View();
        }

        // POST: Pets/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,MicrochipId,Name,Species,VetDoctorId")] Pet pet)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.VetDoctorId = new SelectList(_context.VetDoctors, "Id", "Name", pet.VetDoctorId);
                return View(pet);
            }

            _context.Add(pet);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Pets/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var pet = await _context.Pets.FindAsync(id);
            if (pet == null) return NotFound();

            ViewBag.VetDoctorId = new SelectList(_context.VetDoctors, "Id", "Name", pet.VetDoctorId);

            return View(pet);
        }

        // POST: Pets/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,MicrochipId,Name,Species,VetDoctorId")] Pet pet)
        {
            if (id != pet.Id) return NotFound();

            if (!ModelState.IsValid)
            {
                ViewBag.VetDoctorId = new SelectList(_context.VetDoctors, "Id", "Name", pet.VetDoctorId);
                return View(pet);
            }

            _context.Update(pet);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        // GET: Pets/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var pet = await _context.Pets
                .Include(p => p.VetDoctor)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (pet == null) return NotFound();

            return View(pet);
        }

        // POST: Pets/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var pet = await _context.Pets.FindAsync(id);

            _context.Pets.Remove(pet);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }
    }
}
