using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Assign1VetClinic.Data;
using Assign1VetClinic.Models;

namespace Assign1VetClinic.Controllers
{
    public class PetProfilesController : Controller
    {
        private readonly VetClinicContext _context;

        public PetProfilesController(VetClinicContext context)
        {
            _context = context;
        }

        // GET: PetProfiles
        public async Task<IActionResult> Index()
        {
            var profiles = _context.PetProfiles
                .Include(p => p.Pet);
            return View(await profiles.ToListAsync());
        }

        // GET: PetProfiles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var profile = await _context.PetProfiles
                .Include(p => p.Pet)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (profile == null) return NotFound();

            return View(profile);
        }

        // GET: PetProfiles/Create
        public IActionResult Create()
        {
            ViewBag.PetId = new SelectList(_context.Pets, "Id", "Name");
            return View();
        }

        // POST: PetProfiles/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(
            [Bind("Id,PetId,VetNotes")] PetProfile profile,
            IFormFile notesFile)
        {
            // Handle file upload
            if (notesFile != null && notesFile.Length > 0)
            {
                using var reader = new StreamReader(notesFile.OpenReadStream());
                profile.VetNotes += "\n" + await reader.ReadToEndAsync();
            }

            if (ModelState.IsValid)
            {
                _context.Add(profile);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.PetId = new SelectList(_context.Pets, "Id", "Name", profile.PetId);
            return View(profile);
        }

        // GET: PetProfiles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var profile = await _context.PetProfiles.FindAsync(id);
            if (profile == null) return NotFound();

            ViewBag.PetId = new SelectList(_context.Pets, "Id", "Name", profile.PetId);
            return View(profile);
        }

        // POST: PetProfiles/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id,
            [Bind("Id,PetId,VetNotes")] PetProfile profile,
            IFormFile notesFile)
        {
            if (id != profile.Id) return NotFound();

            if (notesFile != null && notesFile.Length > 0)
            {
                using var reader = new StreamReader(notesFile.OpenReadStream());
                profile.VetNotes += "\n" + await reader.ReadToEndAsync();
            }

            if (ModelState.IsValid)
            {
                _context.Update(profile);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewBag.PetId = new SelectList(_context.Pets, "Id", "Name", profile.PetId);
            return View(profile);
        }

        // GET: PetProfiles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var profile = await _context.PetProfiles
                .Include(p => p.Pet)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (profile == null) return NotFound();

            return View(profile);
        }

        // POST: PetProfiles/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var profile = await _context.PetProfiles.FindAsync(id);
            _context.PetProfiles.Remove(profile);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
    }
}
