using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pacho.Models;

namespace Pacho.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class QuestionsController : Controller
    {
        private readonly BrainPachoContext _context;

        private const int MaxQuestionLength = 500;
        private const int MaxAnswerLength = 200;

        public QuestionsController(BrainPachoContext context)
        {
            _context = context;
        }

        // =========================
        // LIST / DETAILS
        // =========================

        public async Task<IActionResult> Index()
        {
            // Si agregas HasQueryFilter en Answer(IsActive), solo llegan activas.
            var questions = await _context.Questions
                .Include(q => q.Answers)
                .OrderBy(q => q.Order)
                .ToListAsync();

            return View(questions);
        }

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var question = await _context.Questions
                .Include(q => q.Answers)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (question == null) return NotFound();

            return View(question);
        }

        // =========================
        // CREATE
        // =========================

        public IActionResult Create()
        {
            var vm = new QuestionFormViewModel();
            while (vm.Answers.Count < 4) vm.Answers.Add(new AnswerItemVM()); // 4 slots
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(QuestionFormViewModel vm)
        {
            vm.QuestionText = (vm.QuestionText ?? string.Empty).Trim();
            if (vm.QuestionText.Length > MaxQuestionLength)
                ModelState.AddModelError(nameof(vm.QuestionText), $"El texto de la pregunta supera {MaxQuestionLength} caracteres.");

            // Normaliza y toma solo respuestas con texto
            var posted = vm.Answers
                .Select(a => new AnswerItemVM
                {
                    Id = a.Id,
                    AnswerText = (a.AnswerText ?? string.Empty).Trim(),
                    IsCorrect = a.IsCorrect
                })
                .Where(a => !string.IsNullOrWhiteSpace(a.AnswerText))
                .ToList();

            if (posted.Count < 2)
                ModelState.AddModelError("", "Debe haber al menos 2 respuestas con texto.");
            if (!posted.Any(a => a.IsCorrect))
                ModelState.AddModelError("", "Debe marcar al menos una respuesta como correcta.");
            if (posted.Any(a => a.AnswerText.Length > MaxAnswerLength))
                ModelState.AddModelError("", $"Alguna respuesta supera {MaxAnswerLength} caracteres.");

            // Orden único
            if (await _context.Questions.AnyAsync(q => q.Order == vm.Order))
                ModelState.AddModelError(nameof(vm.Order), "Ya existe una pregunta con este orden.");

            if (!ModelState.IsValid)
            {
                while (vm.Answers.Count < 4) vm.Answers.Add(new AnswerItemVM());
                return View(vm);
            }

            var question = new Question
            {
                QuestionText = vm.QuestionText,
                Order = vm.Order,
                CreatedAt = DateTime.Now
            };

            foreach (var a in posted)
            {
                question.Answers.Add(new Answer
                {
                    AnswerText = a.AnswerText,
                    IsCorrect = a.IsCorrect,
                    // Soft delete: nuevas siempre activas
                    IsActive = true
                });
            }

            _context.Questions.Add(question);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Pregunta creada exitosamente con {posted.Count} respuestas.";
            return RedirectToAction(nameof(Index));
        }

        // =========================
        // EDIT
        // =========================

        // GET: Questions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var question = await _context.Questions
                // Si tienes HasQueryFilter en Answer(IsActive), vendrán solo activas
                .Include(q => q.Answers)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (question == null) return NotFound();

            var vm = new QuestionFormViewModel
            {
                Id = question.Id,
                QuestionText = question.QuestionText,
                Order = question.Order,
                Answers = question.Answers
                    .OrderBy(a => a.Id)
                    .Select(a => new AnswerItemVM
                    {
                        Id = a.Id,
                        AnswerText = a.AnswerText,
                        IsCorrect = a.IsCorrect
                    }).ToList()
            };

            while (vm.Answers.Count < 4) vm.Answers.Add(new AnswerItemVM());
            ViewBag.QuestionId = question.Id;
            ViewBag.CurrentAnswersCount = question.Answers.Count;

            return View(vm);
        }

        // POST: Questions/Edit/5  (Soft delete a prueba de FK)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, QuestionFormViewModel vm)
        {
            if (id != vm.Id) return BadRequest();

            vm.QuestionText = (vm.QuestionText ?? string.Empty).Trim();
            if (vm.QuestionText.Length > MaxQuestionLength)
                ModelState.AddModelError(nameof(vm.QuestionText), $"El texto de la pregunta supera {MaxQuestionLength} caracteres.");

            // Normaliza y toma solo respuestas con texto (conservando Id)
            var posted = vm.Answers
                .Select(a => new AnswerItemVM
                {
                    Id = a.Id,
                    AnswerText = (a.AnswerText ?? string.Empty).Trim(),
                    IsCorrect = a.IsCorrect
                })
                .Where(a => !string.IsNullOrWhiteSpace(a.AnswerText))
                .ToList();

            if (posted.Count < 2)
                ModelState.AddModelError("", $"Debe mantener al menos 2 respuestas con texto. Actualmente tiene {posted.Count}.");
            if (!posted.Any(a => a.IsCorrect))
                ModelState.AddModelError("", "Debe mantener al menos una respuesta marcada como correcta.");
            if (posted.Any(a => a.AnswerText.Length > MaxAnswerLength))
                ModelState.AddModelError("", $"Alguna respuesta supera {MaxAnswerLength} caracteres.");

            // Orden único (excluye esta pregunta)
            if (await _context.Questions.AnyAsync(q => q.Order == vm.Order && q.Id != id))
                ModelState.AddModelError(nameof(vm.Order), "Ya existe una pregunta con este orden.");

            if (!ModelState.IsValid)
            {
                while (vm.Answers.Count < 4) vm.Answers.Add(new AnswerItemVM());
                ViewBag.QuestionId = id;
                ViewBag.CurrentAnswersCount = posted.Count;
                return View(vm);
            }

            using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                // Trae TODAS las respuestas (activas e inactivas si en el futuro usas HasQueryFilter)
                var question = await _context.Questions
                    .Include(q => q.Answers)
                    .FirstOrDefaultAsync(q => q.Id == id);

                if (question == null) return NotFound();

                // 1) Actualiza la pregunta
                question.QuestionText = vm.QuestionText;
                question.Order = vm.Order;

                // 2) Índices y mapas
                var postedExistingIds = posted.Where(a => a.Id > 0).Select(a => a.Id).ToHashSet();
                var existingById = question.Answers.ToDictionary(a => a.Id, a => a);

                // 3) Marcar como INACTIVAS o eliminar las que ya no están en el form
                foreach (var ans in question.Answers.ToList())
                {
                    bool stillPosted = postedExistingIds.Contains(ans.Id);
                    if (stillPosted) continue; // Se actualizará abajo

                    // ¿Se está quitando de la UI? decidir soft/hard según uso
                    bool used = await _context.ExpertAnswers.AnyAsync(ea => ea.AnswerId == ans.Id);

                    if (used)
                    {
                        // SOFT DELETE: no romper FK
                        ans.IsActive = false;
                        _context.Answers.Update(ans);
                    }
                    else
                    {
                        // HARD DELETE seguro (no tiene ExpertAnswers)
                        _context.Answers.Remove(ans);
                    }
                }

                // 4) Actualizar las existentes que quedaron (Id > 0)
                foreach (var aVm in posted.Where(a => a.Id > 0))
                {
                    if (!existingById.TryGetValue(aVm.Id, out var ans))
                        continue; // desaparecida/ID inválido

                    ans.AnswerText = aVm.AnswerText;
                    ans.IsCorrect = aVm.IsCorrect;

                    // Si estaba inactiva y volvió a la UI, reactivamos
                    ans.IsActive = true;
                    _context.Answers.Update(ans);
                }

                // 5) Agregar nuevas (Id == 0)
                foreach (var aVm in posted.Where(a => a.Id == 0))
                {
                    var newAns = new Answer
                    {
                        AnswerText = aVm.AnswerText,
                        IsCorrect = aVm.IsCorrect,
                        QuestionId = question.Id,
                        IsActive = true
                    };
                    question.Answers.Add(newAns);
                }

                _context.Questions.Update(question);

                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                TempData["SuccessMessage"] = "Pregunta y respuestas actualizadas correctamente.";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                while (vm.Answers.Count < 4) vm.Answers.Add(new AnswerItemVM());
                ModelState.AddModelError("", $"Error al actualizar la pregunta: {ex.GetBaseException().Message}");
                return View(vm);
            }
        }

        // =========================
        // DELETE (protegido por ExpertAnswers)
        // =========================

        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var question = await _context.Questions
                .Include(q => q.Answers)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (question == null) return NotFound();

            ViewBag.HasExpertAnswers = await _context.ExpertAnswers.AnyAsync(ea => ea.QuestionId == id);
            return View(question);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var question = await _context.Questions
                    .Include(q => q.Answers)
                    .FirstOrDefaultAsync(q => q.Id == id);

                if (question != null)
                {
                    bool hasExpertAnswers = await _context.ExpertAnswers.AnyAsync(ea => ea.QuestionId == id);
                    if (hasExpertAnswers)
                    {
                        TempData["ErrorMessage"] = "No se puede eliminar la pregunta porque tiene respuestas de expertos asociadas.";
                        return RedirectToAction(nameof(Index));
                    }

                    _context.Questions.Remove(question);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = $"Pregunta #{question.Order} eliminada exitosamente.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error al eliminar la pregunta: " + ex.GetBaseException().Message;
            }

            return RedirectToAction(nameof(Index));
        }

        // =========================
        // UTILIDADES (AJAX)
        // =========================

        private bool QuestionExists(int id) => _context.Questions.Any(e => e.Id == id);

        [HttpGet]
        public async Task<JsonResult> ValidateOrder(int order, int? questionId = null)
        {
            try
            {
                var q = _context.Questions.Where(x => x.Order == order);
                if (questionId.HasValue) q = q.Where(x => x.Id != questionId.Value);
                return Json(!await q.AnyAsync());
            }
            catch { return Json(false); }
        }

        [HttpGet]
        public async Task<JsonResult> GetNextOrder()
        {
            try
            {
                var max = await _context.Questions.AnyAsync()
                    ? await _context.Questions.MaxAsync(q => q.Order)
                    : 0;
                return Json(max + 1);
            }
            catch { return Json(1); }
        }

        [HttpPost]
        public JsonResult ValidateAnswers([FromBody] List<AnswerItemVM> answers)
        {
            try
            {
                var withText = answers?
                    .Select(a => new { Text = (a.AnswerText ?? string.Empty).Trim(), a.IsCorrect })
                    .Where(a => !string.IsNullOrWhiteSpace(a.Text))
                    .ToList() ?? new();

                var msgs = new List<string>();
                if (withText.Count < 2) msgs.Add($"Necesitas al menos 2 respuestas. Actualmente tienes {withText.Count}.");
                if (!withText.Any(a => a.IsCorrect)) msgs.Add("Debe haber al menos 1 respuesta marcada como correcta.");
                if (withText.Any(a => a.Text.Length > MaxAnswerLength)) msgs.Add($"Alguna respuesta supera {MaxAnswerLength} caracteres.");

                return Json(new
                {
                    isValid = withText.Count >= 2 && withText.Any(a => a.IsCorrect) && msgs.Count == 0,
                    totalAnswers = withText.Count,
                    correctAnswers = withText.Count(a => a.IsCorrect),
                    canRemove = withText.Count > 2,
                    messages = msgs
                });
            }
            catch
            {
                return Json(new { isValid = false, messages = new[] { "Error al validar respuestas." } });
            }
        }

        [HttpGet]
        public async Task<JsonResult> GetStatistics()
        {
            try
            {
                var questions = await _context.Questions.Include(q => q.Answers).ToListAsync();
                var stats = new
                {
                    totalQuestions = questions.Count,
                    totalAnswers = questions.Sum(q => q.Answers.Count),
                    totalCorrectAnswers = questions.Sum(q => q.Answers.Count(a => a.IsCorrect)),
                    averageAnswersPerQuestion = questions.Count > 0 ? Math.Round((double)questions.Sum(q => q.Answers.Count) / questions.Count, 1) : 0,
                    lastOrder = questions.Any() ? questions.Max(q => q.Order) : 0,
                    questionsWithMultipleCorrect = questions.Count(q => q.Answers.Count(a => a.IsCorrect) > 1)
                };
                return Json(stats);
            }
            catch
            {
                return Json(new { error = "Error al obtener estadísticas." });
            }
        }

        [HttpGet]
        public async Task<JsonResult> SearchQuestions(string searchTerm)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                    return Json(new List<object>());

                var questions = await _context.Questions
                    .Include(q => q.Answers)
                    .Where(q => q.QuestionText.Contains(searchTerm))
                    .OrderBy(q => q.Order)
                    .Take(10)
                    .Select(q => new
                    {
                        id = q.Id,
                        order = q.Order,
                        questionText = q.QuestionText.Length > 100 ? q.QuestionText.Substring(0, 100) + "..." : q.QuestionText,
                        answersCount = q.Answers.Count,
                        correctAnswersCount = q.Answers.Count(a => a.IsCorrect),
                        createdAt = q.CreatedAt.ToString("dd/MM/yyyy")
                    })
                    .ToListAsync();

                return Json(questions);
            }
            catch
            {
                return Json(new List<object>());
            }
        }

        [HttpPost]
        public async Task<JsonResult> ChangeOrder(int questionId, int newOrder)
        {
            try
            {
                var q = await _context.Questions.FindAsync(questionId);
                if (q == null) return Json(new { success = false, message = "Pregunta no encontrada." });

                bool exists = await _context.Questions.AnyAsync(x => x.Order == newOrder && x.Id != questionId);
                if (exists) return Json(new { success = false, message = "El nuevo orden ya está en uso." });

                var old = q.Order;
                q.Order = newOrder;
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = $"Orden cambiado de {old} a {newOrder} exitosamente." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al cambiar el orden: " + ex.GetBaseException().Message });
            }
        }

        [HttpPost]
        public async Task<JsonResult> DuplicateQuestion(int questionId)
        {
            try
            {
                var original = await _context.Questions
                    .Include(q => q.Answers)
                    .FirstOrDefaultAsync(q => q.Id == questionId);

                if (original == null)
                    return Json(new { success = false, message = "Pregunta no encontrada." });

                var newOrder = (await _context.Questions.MaxAsync(q => q.Order)) + 1;

                var copy = new Question
                {
                    QuestionText = original.QuestionText + " (Copia)",
                    Order = newOrder,
                    CreatedAt = DateTime.Now
                };
                _context.Questions.Add(copy);
                await _context.SaveChangesAsync();

                foreach (var oa in original.Answers)
                {
                    _context.Answers.Add(new Answer
                    {
                        AnswerText = oa.AnswerText,
                        IsCorrect = oa.IsCorrect,
                        QuestionId = copy.Id,
                        IsActive = true
                    });
                }
                await _context.SaveChangesAsync();

                return Json(new { success = true, message = $"Pregunta duplicada con orden {newOrder}.", newQuestionId = copy.Id });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al duplicar la pregunta: " + ex.GetBaseException().Message });
            }
        }
    }
}
