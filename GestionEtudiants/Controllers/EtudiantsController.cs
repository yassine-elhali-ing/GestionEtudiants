
using GestionEtudiants.Data;
using GestionEtudiants.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GestionEtudiants.Controllers
{
    public class EtudiantsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EtudiantsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ===============================
        // READ : Afficher la liste
        // ===============================
        public async Task<IActionResult> Index(string? searchString)
        {
            var query = _context.Etudiants.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(searchString))
            {
                query = query.Where(e =>
                    e.Nom.Contains(searchString) ||
                    e.Prenom.Contains(searchString) ||
                    (e.Email != null && e.Email.Contains(searchString))
                );
            }

            ViewData["SearchString"] = searchString;

            var etudiants = await query
                .OrderBy(e => e.Nom)
                .ThenBy(e => e.Prenom)
                .ToListAsync();

            return View(etudiants);
        }

        // ===============================
        // CREATE : Afficher le formulaire
        // ===============================
        public IActionResult Create()
        {
            return View();
        }

        // ===============================
        // CREATE : Enregistrer un étudiant
        // ===============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Etudiant etudiant)
        {
            if (ModelState.IsValid)
            {
                _context.Etudiants.Add(etudiant);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(etudiant);
        }

        // ===============================
        // UPDATE : Afficher le formulaire
        // ===============================
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var etudiant = await _context.Etudiants.FindAsync(id);

            if (etudiant == null)
            {
                return NotFound();
            }

            return View(etudiant);
        }

        // ===============================
        // UPDATE : Enregistrer les modifications
        // ===============================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Etudiant etudiant)
        {
            if (id != etudiant.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                var etudiantExistant =
                    await _context.Etudiants.FindAsync(id);

                if (etudiantExistant == null)
                {
                    return NotFound();
                }

                etudiantExistant.Nom = etudiant.Nom;
                etudiantExistant.Prenom = etudiant.Prenom;
                etudiantExistant.Age = etudiant.Age;
                etudiantExistant.Email = etudiant.Email;

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(etudiant);
        }

        // ===============================
        // DELETE : Afficher la confirmation
        // ===============================
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var etudiant = await _context.Etudiants
                .FirstOrDefaultAsync(e => e.Id == id);

            if (etudiant == null)
            {
                return NotFound();
            }

            return View(etudiant);
        }

        // ===============================
        // DELETE : Confirmer la suppression
        // ===============================
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var etudiant = await _context.Etudiants.FindAsync(id);

            if (etudiant != null)
            {
                _context.Etudiants.Remove(etudiant);

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
