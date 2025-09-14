using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pacho.Models;

namespace Pacho.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class AdminController : Controller
    {
        private readonly BrainPachoContext _context;
        public AdminController(BrainPachoContext context)
        {
            _context = context;
        }

        // --- 1. PendingExperts (solicitudes) ---
        // GET: Admin/PendingExperts
        public async Task<IActionResult> PendingExperts()
        {
            var pending = await _context.Experts
                .Where(e => e.User.Status == 2 && e.TestState == "pendiente")
                .Include(e => e.User)
                .ToListAsync();
            return View(pending);
        }

        // POST: Admin/EnableTest/5
        // ← Funcionalidad original: habilita prueba
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> EnableTest(int id)
        {
            var expert = await _context.Experts
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.IdExpert == id);
            if (expert == null) return NotFound();
            expert.TestState = "habilitado";
            expert.User.Status = 2;
            expert.ApprovalDate = DateTime.Now;

            await _context.SaveChangesAsync();
            TempData["Mensaje"] = "La prueba fue habilitada exitosamente.";
            return RedirectToAction(nameof(PendingExperts));
        }

        // POST: Admin/DeleteRequest/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRequest(int id)
        {
            var expert = await _context.Experts
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.IdExpert == id);
            if (expert == null) return NotFound();

            _context.Experts.Remove(expert);
            await _context.SaveChangesAsync();
            TempData["Mensaje"] = "La solicitud fue eliminada exitosamente.";
            return RedirectToAction(nameof(PendingExperts));
        }

        // --- 2. Experts (todos los expertos) ---
        // GET: Admin/Experts
        public async Task<IActionResult> Experts()
        {
            var all = await _context.Experts
                .Include(e => e.User)
                .ToListAsync();
            return View(all);
        }

        // POST: Admin/ToggleStatus/5
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var expert = await _context.Experts
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.IdExpert == id);
            if (expert == null) return NotFound();

            // alterna entre activo (1) e inactivo (2)
            expert.User.Status = expert.User.Status == 1 ? 2 : 1;
            await _context.SaveChangesAsync();

            TempData["Mensaje"] = expert.User.Status == 1
                ? "Experto activado correctamente."
                : "Experto desactivado correctamente.";

            return RedirectToAction(nameof(Experts));
        }

        // GET: Admin/ViewAnswers/5
        public async Task<IActionResult> ViewAnswers(int id)
        {
            // Cabecera con datos del experto
            ViewBag.Expert = await _context.Experts
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.IdExpert == id);

            // Respuestas guardadas
            var answers = await _context.ExpertAnswers
                .Where(a => a.ExpertId == id)
                .Include(a => a.Question)
                .Include(a => a.Answer)
                .OrderBy(a => a.AnsweredAt)
                .ToListAsync();

            return View(answers);
        }
        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var experto = await _context.Experts
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.IdExpert == id);

            if (experto == null)
                return NotFound();

            return View(experto);
        }
    }
}
