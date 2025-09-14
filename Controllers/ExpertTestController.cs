using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Primitives;
using Pacho.Models;
using System.Security.Claims;

namespace Pacho.Controllers
{
    [Authorize(Roles = "Experto")]
    public class ExpertTestController : Controller
    {
        private readonly BrainPachoContext _context;

        public ExpertTestController(BrainPachoContext context)
        {
            _context = context;
        }

        // GET: /ExpertTest/TakeTest
        [HttpGet]
        public async Task<IActionResult> TakeTest()
        {
            // Usuario/experto actual
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out var userId)) return Unauthorized();

            var expert = await _context.Experts.AsNoTracking()
                .FirstOrDefaultAsync(e => e.UserId == userId);
            if (expert == null) return Forbid();

            // Debe estar habilitado para presentar
            if (!string.Equals(expert.TestState, "habilitado", StringComparison.OrdinalIgnoreCase))
                return View("~/Views/Account/AccessDenied.cshtml");

            // Trae SOLO preguntas válidas:
            //  - al menos 2 respuestas activas
            //  - exactamente 1 correcta activa (selección única)
            var model = await _context.Questions
                .Where(q => q.Answers.Count(a => a.IsActive) >= 2)
                .Where(q => q.Answers.Count(a => a.IsActive && a.IsCorrect) == 1)
                .OrderBy(q => q.Order)
                .Select(q => new Question
                {
                    Id = q.Id,
                    QuestionText = q.QuestionText,
                    Answers = q.Answers
                        .Where(a => a.IsActive)
                        .OrderBy(a => a.Id)
                        .Select(a => new Answer
                        {
                            Id = a.Id,
                            AnswerText = a.AnswerText
                        })
                        .ToList()
                })
                .AsNoTracking()
                .ToListAsync();

            if (model.Count == 0)
            {
                TempData["ErrorMessage"] = "No hay preguntas válidas para el test (verifica que cada pregunta tenga 2+ respuestas activas y exactamente 1 correcta).";
                return RedirectToAction("Index", "Home");
            }

            return View(model); // Tu TakeTest.cshtml (List<Question>) ya funciona con esto
        }

        // POST: /ExpertTest/SubmitTest
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitTest()
        {
            // Usuario/experto actual
            var userIdStr = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!int.TryParse(userIdStr, out var userId)) return Unauthorized();

            var expert = await _context.Experts.FirstOrDefaultAsync(e => e.UserId == userId);
            if (expert == null) return Forbid();

            // Preguntas válidas (mismo criterio del GET)
            var questions = await _context.Questions
                .Where(q => q.Answers.Count(a => a.IsActive) >= 2)
                .Where(q => q.Answers.Count(a => a.IsActive && a.IsCorrect) == 1)
                .Select(q => new { q.Id })
                .ToListAsync();

            var questionIds = questions.Select(q => q.Id).ToList();

            // Lectura del form: respuestas[<questionId>] = <answerId>
            var selected = new Dictionary<int, int>();
            foreach (var qid in questionIds)
            {
                var key = $"respuestas[{qid}]";
                if (Request.Form.TryGetValue(key, out StringValues sv) &&
                    int.TryParse(sv.ToString(), out int ansId))
                {
                    selected[qid] = ansId;
                }
            }

            // Validación: deben venir TODAS
            if (selected.Count != questionIds.Count)
            {
                TempData["ErrorMessage"] = "Debes responder todas las preguntas antes de enviar.";
                return RedirectToAction(nameof(TakeTest));
            }

            // Id de la ÚNICA respuesta correcta por pregunta (activa)
            var correctByQ = await _context.Questions
                .Where(q => questionIds.Contains(q.Id))
                .Select(q => new
                {
                    q.Id,
                    CorrectId = q.Answers
                        .Where(a => a.IsActive && a.IsCorrect)
                        .Select(a => a.Id)
                        .FirstOrDefault()
                })
                .ToDictionaryAsync(x => x.Id, x => x.CorrectId);

            int total = questionIds.Count;
            int aciertos = 0;
            var now = DateTime.Now;

            // Guardar selección y contar aciertos
            foreach (var kv in selected)
            {
                int qid = kv.Key;
                int answerId = kv.Value;
                int correctId = correctByQ.TryGetValue(qid, out var c) ? c : 0;

                if (correctId > 0 && answerId == correctId)
                    aciertos++;

                _context.ExpertAnswers.Add(new ExpertAnswer
                {
                    ExpertId = expert.IdExpert,
                    QuestionId = qid,
                    AnswerId = answerId,
                    AnsweredAt = now
                });
            }

            await _context.SaveChangesAsync();

            // Nota % y actualización de estado
            double nota = total > 0 ? (aciertos * 100.0 / total) : 0.0;

            var user = await _context.Users.FirstOrDefaultAsync(u => u.IdUser == expert.UserId);
            expert.TestGrade = Math.Round(nota, 2);

            if (nota >= 60.0)
            {
                expert.TestState = "aprobado";
                expert.ApprovalDate = now;
                if (string.IsNullOrEmpty(expert.ConfidenceLevel))
                    expert.ConfidenceLevel = "principiante";
                if (user != null) user.Status = 1; // activo
            }
            else
            {
                expert.TestState = "reprobado";
                if (user != null) user.Status = 3; // inactivo
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Test finalizado. Aciertos: {aciertos}/{total} — Nota: {nota:0.##}%";
            return RedirectToAction("Resultado");
        }
        [HttpGet]
        public async Task<IActionResult> Resultado()
        {
            var email = User.Identity?.Name;
            if (string.IsNullOrEmpty(email))
                return Unauthorized();

            // Buscar el usuario actual
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);
            if (user == null)
                return NotFound();

            // Buscar el experto asociado
            var expert = await _context.Experts
                .Include(e => e.User) // opcional, si necesitas datos del usuario
                .FirstOrDefaultAsync(e => e.UserId == user.IdUser);

            if (expert == null)
                return NotFound();

            // Si todavía no tiene nota asignada, no debería poder ver esta vista
            if (expert.TestGrade == null)
            {
                TempData["ErrorMessage"] = "Aún no has finalizado la prueba.";
                return RedirectToAction("TakeTest");
            }

            return View(expert); // → Renderiza tu Result.cshtml
        }
        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
