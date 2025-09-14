using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pacho.Models;

namespace Pacho.Controllers
{
    public class DiagnosticsController : Controller
    {
        private readonly BrainPachoContext _context;
        public DiagnosticsController(BrainPachoContext context) => _context = context;

        // GET: /Diagnostics
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // Muestra las 10 preguntas en orden + sus respuestas (para verificar Yes/No)
            var list = await _context.DiagnosticQuestions
                .Include(q => q.Answers.OrderBy(a => a.AnswerOrder))
                .OrderBy(q => q.QuestionOrder)
                .ToListAsync();

            return View(list);
        }

        // GET: /Diagnostics/Edit/5
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var q = await _context.DiagnosticQuestions
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            if (q == null) return NotFound();

            var vm = new DiagnosticQuestionEditVM
            {
                Id = q.Id,
                QuestionOrder = q.QuestionOrder,
                QuestionText = q.QuestionText
            };
            return View(vm);
        }

        // POST: /Diagnostics/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(DiagnosticQuestionEditVM vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var q = await _context.DiagnosticQuestions.FirstOrDefaultAsync(x => x.Id == vm.Id);
            if (q == null) return NotFound();

            // Solo se edita el texto y el orden. Las respuestas siguen fijas Yes/No.
            q.QuestionOrder = vm.QuestionOrder;
            q.QuestionText  = vm.QuestionText;

            try
            {
                await _context.SaveChangesAsync();
                TempData["Msg"] = "Question updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            catch (DbUpdateException ex)
            {
                // Por ejemplo, si rompes el índice único de question_order
                ModelState.AddModelError(string.Empty, $"Unable to save changes: {ex.GetBaseException().Message}");
                return View(vm);
            }
        }
    }

    // ViewModel simple para edición
    public class DiagnosticQuestionEditVM
    {
        public int Id { get; set; }

        [System.ComponentModel.DataAnnotations.Required]
        [System.ComponentModel.DataAnnotations.StringLength(255)]
        public string QuestionText { get; set; } = "";

        public int QuestionOrder { get; set; }
    }
}
