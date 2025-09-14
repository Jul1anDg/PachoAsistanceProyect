using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pacho.Models;

namespace Pacho.Controllers
{
    [Authorize(Policy = "ActiveExpert")]
    public class TreatmentController : Controller
    {
        private readonly BrainPachoContext _context;

        public TreatmentController(BrainPachoContext context)
        {
            _context = context;
        }
        // GET: Treatment
        public async Task<IActionResult> Index()
        {
            // 1) Obtener el ID de usuario actual
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));

            // 2) Cargar el experto
            var expert = await _context.Experts
                .FirstOrDefaultAsync(e => e.UserId == userId);
            if (expert == null)
                return Forbid();

            // 3) Traer los tratamientos de ese experto incluyendo la información de la enfermedad
            var tratamientos = await _context.Treatments
                .Where(t => t.ExpertId == expert.IdExpert)
                .Include(t => t.Disease)
                .OrderByDescending(t => t.CreationDate)
                .ToListAsync();

            // —————— Aquí agregas las estadísticas ——————
            ViewBag.TotalTreatments = tratamientos.Count;
            ViewBag.ThisMonthTreatments = tratamientos
                .Count(t => t.CreationDate.Year == DateTime.Now.Year
                         && t.CreationDate.Month == DateTime.Now.Month);
            ViewBag.TreatmentTypes = tratamientos
                .Select(t => t.TreatmentType)
                .Distinct()
                .Count();
            // ————————————————————————————————————————

            return View(tratamientos);
        }
        public async Task<IActionResult> Create()
        {
            ViewBag.Diseases = await _context.Diseases
                .Where(d => d.Asset)
                .OrderBy(d => d.CommonName)
                .ToListAsync();
            return View();
        }

        // POST: Treatment/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Treatment treatment)
        {
            if (!ModelState.IsValid)
            {
                foreach (var entry in ModelState)
                {
                    foreach (var error in entry.Value.Errors)
                    {
                        Console.WriteLine($"ModelState Error: {entry.Key} → {error.ErrorMessage}");
                    }
                }

                ViewBag.Diseases = await _context.Diseases
                    .Where(d => d.Asset)
                    .OrderBy(d => d.CommonName)
                    .ToListAsync();
                return View(treatment);
            }

            // 1) Obtengo el experto autenticado
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var expert = await _context.Experts
                .FirstOrDefaultAsync(e => e.UserId == userId);
            if (expert == null)
            {
                ModelState.AddModelError("", "No se encontró un perfil de experto asociado.");
                ViewBag.Diseases = await _context.Diseases
                    .Where(d => d.Asset)
                    .OrderBy(d => d.CommonName)
                    .ToListAsync();
                return View(treatment);
            }

            // 2) Completo los datos del tratamiento
            treatment.ExpertId = expert.IdExpert;
            treatment.CreationDate = DateTime.Now;
            treatment.Status = true;

            // 3) Lo agrego al contexto
            _context.Treatments.Add(treatment);

            // 4) Aumento el contador de tratamientos en la enfermedad
            var disease = await _context.Diseases
                .FirstOrDefaultAsync(d => d.IdDisease == treatment.DiseaseId);
            if (disease != null)
            {
                // aquí no usamos '??' porque es int no nullable
                disease.TreatmentsTotal = disease.TreatmentsTotal + 1;
                // o simplemente: disease.TreatmentsTotal++;
            }

            // 5) Guardo todo en la base de datos
            await _context.SaveChangesAsync();

            TempData["Success"] = "Tratamiento registrado correctamente.";
            return RedirectToAction("Index", "Treatment");
        }
        // GET: Treatment/Details/5
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var tratamiento = await _context.Treatments
                .Include(t => t.Disease)
                .Include(t => t.Expert)
                .FirstOrDefaultAsync(t => t.IdTreatment == id);

            if (tratamiento == null)
                return NotFound();

            // Asegurarse de que el experto actual sea dueño del tratamiento
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var experto = await _context.Experts.FirstOrDefaultAsync(e => e.UserId == userId);
            if (experto == null || tratamiento.ExpertId != experto.IdExpert)
                return Forbid();

            return View(tratamiento);
        }

        // GET: Treatment/Delete/5
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var tratamiento = await _context.Treatments
                .Include(t => t.Disease)
                .FirstOrDefaultAsync(t => t.IdTreatment == id);

            if (tratamiento == null)
                return NotFound();

            // Verificar propietario
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var experto = await _context.Experts.FirstOrDefaultAsync(e => e.UserId == userId);
            if (experto == null || tratamiento.ExpertId != experto.IdExpert)
                return Forbid();

            return View(tratamiento);
        }

        // POST: Treatment/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var tratamiento = await _context.Treatments.FindAsync(id);
            if (tratamiento == null)
                return NotFound();

            // Verificar propietario
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var experto = await _context.Experts.FirstOrDefaultAsync(e => e.UserId == userId);
            if (experto == null || tratamiento.ExpertId != experto.IdExpert)
                return Forbid();

            _context.Treatments.Remove(tratamiento);

            // Además, decrementar el contador en Disease si lo deseas:
            var enfermedad = await _context.Diseases.FindAsync(tratamiento.DiseaseId);
            if (enfermedad != null && enfermedad.TreatmentsTotal > 0)
            {
                enfermedad.TreatmentsTotal--;
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        // En TreatmentController.cs
        // GET: Treatment/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            ViewBag.Diseases = await _context.Diseases
                .Where(d => d.Asset)
                .OrderBy(d => d.CommonName)
                .ToListAsync();

            var treatment = await _context.Treatments
                .FirstOrDefaultAsync(t => t.IdTreatment == id);

            if (treatment == null)
                return NotFound();

            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var experto = await _context.Experts.FirstOrDefaultAsync(e => e.UserId == userId);
            if (experto == null || treatment.ExpertId != experto.IdExpert)
                return Forbid();

            return View(treatment);
        }

        // POST: Treatment/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Pacho.Models.Treatment treatment)
        {
            // 1) Validación del modelo
            if (!ModelState.IsValid)
            {
                ViewBag.Diseases = await _context.Diseases
                    .Where(d => d.Asset)
                    .OrderBy(d => d.CommonName)
                    .ToListAsync();
                return View(treatment);
            }

            // 2) Verificar propietario
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            var experto = await _context.Experts.FirstOrDefaultAsync(e => e.UserId == userId);
            var existing = await _context.Treatments
                .FirstOrDefaultAsync(t => t.IdTreatment == treatment.IdTreatment);

            if (experto == null || existing == null || existing.ExpertId != experto.IdExpert)
                return Forbid();

            // 3) Actualizar campos
            existing.DiseaseId = treatment.DiseaseId;
            existing.TreatmentType = treatment.TreatmentType;
            existing.Description = treatment.Description;
            existing.RecommendedProducts = treatment.RecommendedProducts;
            existing.Frequency = treatment.Frequency;
            existing.Precautions = treatment.Precautions;
            existing.WeatherConditions = treatment.WeatherConditions;
            existing.DiasMejoriaVisual = treatment.DiasMejoriaVisual;
            existing.Environment = treatment.Environment;


            await _context.SaveChangesAsync();

            TempData["Success"] = "Tratamiento actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

    }
}
