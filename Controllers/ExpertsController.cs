using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using Pacho.Models;

namespace Pacho.Controllers
{
    public class ExpertsController : Controller
    {
        private readonly BrainPachoContext _context;

        public ExpertsController(BrainPachoContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult RegisterExpert()
        {
            ViewBag.ExperienceTypes = new SelectList(new[] { "Empírica", "Técnica", "Profesional", "Tradición" });
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RegisterExpert(ExpertRegistrationViewModel model)
        {
            // Siempre repoblar antes de cualquier return View(...)
            ViewBag.ExperienceTypes = new SelectList(new[] { "Empírica", "Técnica", "Profesional", "Tradición" });

            if (!ModelState.IsValid)
                return View(model);

            if (await _context.Users.AnyAsync(u => u.Email == model.Email))
            {
                ModelState.AddModelError(nameof(model.Email), "Este correo ya está registrado.");
                return View(model);
            }

            // CREACIÓN
            var user = new User
            {
                Email = model.Email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                Name = model.Name,
                LastName = model.LastName,
                Phone = model.Phone,
                Role = 3,
                Status = 2,
                RegistrationDate = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var expert = new Expert
            {
                UserId = user.IdUser,
                ExperienceType = model.ExperienceType,
                ExperienceYears = model.ExperienceYears,
                TestState = "pendiente",
                ConfidenceLevel = "nuevo"
            };

            _context.Experts.Add(expert);
            await _context.SaveChangesAsync();

            ViewBag.SolicitudEnviada = true;
            return View();
        }
    }
}
