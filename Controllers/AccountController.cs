using Microsoft.AspNetCore.Authentication;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pacho.Models;
using Pacho.Models.ViewModels;
using Pacho.Services;
using Microsoft.AspNetCore.WebUtilities;
using System.Composition;
using System.Security.Claims;
using Microsoft.AspNetCore.Hosting;

public class AccountController : Controller
{
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly BrainPachoContext _context;
    private readonly IEmailService _email;

    public AccountController(
        BrainPachoContext context,
        IEmailService email,
        IWebHostEnvironment webHostEnvironment)
    {
        _context = context;
        _email = email;
        _webHostEnvironment = webHostEnvironment;

    }
    [HttpGet]
    [AllowAnonymous]
    public IActionResult ForgotPassword()
            => View(new ForgotPasswordViewModel());

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        // Mensaje genérico (no revelar si existe o no)
        ViewBag.Message = "Si el correo existe, te enviaremos un enlace para restablecer tu contraseña.";

        var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == model.Email && u.Status == 1);
        if (user == null)
            return View(); // no enumeramos usuarios

        // Generar token raw (para el link)
        var rawTokenBytes = RandomNumberGenerator.GetBytes(32);
        var rawToken = WebEncoders.Base64UrlEncode(rawTokenBytes);

        // Guardar hash del token en BD
        var tokenHash = Sha256(rawToken);
        user.RecoveryToken = tokenHash;
        user.RetokenExpirationDate = DateTime.UtcNow.AddMinutes(30);
        await _context.SaveChangesAsync();

        // URL de restablecimiento con el token RAW
        var resetUrl = Url.Action("ResetPassword", "Account", new { token = rawToken }, Request.Scheme);

        var templatePath = Path.Combine(_webHostEnvironment.WebRootPath, "email-templates", "ResetPasswordTemplate.html");
        var html = await System.IO.File.ReadAllTextAsync(templatePath);

        html = html.Replace("{{RESET_URL}}", resetUrl);

        await _email.SendAsync(user.Email, "Restablecimiento de contraseña", html);
        return View();
    }

    private static string Sha256(string input)
    {
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
        var sb = new StringBuilder(bytes.Length * 2);
        foreach (var b in bytes) sb.AppendFormat("{0:x2}", b);
        return sb.ToString();
    }



    // ------------------- RESET PASSWORD -------------------

    [HttpGet]
    [AllowAnonymous]
    public IActionResult ResetPassword(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return BadRequest("Token faltante.");

        // Entregamos el token RAW a la vista (se validará por hash en POST)
        return View(new ResetPasswordViewModel { Token = token });
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var tokenHash = Sha256(model.Token);

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.RecoveryToken == tokenHash && u.RetokenExpirationDate > DateTime.UtcNow);

        if (user == null)
        {
            ModelState.AddModelError("", "El enlace no es válido o ya expiró.");
            return View(model);
        }

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.NewPassword);
        user.RecoveryToken = null;
        user.RetokenExpirationDate = null;
        await _context.SaveChangesAsync();

        TempData["Success"] = "Tu contraseña fue restablecida correctamente. Inicia sesión.";
        return RedirectToAction("Login", "Account");
    }


    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Login()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        if (User.Identity.IsAuthenticated)
        {
            if (User.IsInRole("SuperAdmin"))
                return RedirectToAction("Experts", "Admin");

            if (User.IsInRole("Admin"))
                return RedirectToAction("Dashboard", "Admin");

            if (User.IsInRole("Experto"))
                return RedirectToAction("Index", "Treatment"); // O redirige según lógica

            if (User.IsInRole("Usuario"))
                return RedirectToAction("Index", "User");

            return RedirectToAction("Index", "Home");
        }

        return View();
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string password)
    {
        // 1) Validaciones de email/password…
        var user = await _context.Users
         .Include(u => u.RoleNavigation)
         .FirstOrDefaultAsync(u =>
             u.Email == email &&
             (u.Status == 1 || u.Status == 2 || u.Status == 3));


        if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
        {
            ModelState.AddModelError("", "Usuario o contraseña inválidos.");
            return View();
        }

        // 2) Si es Experto, recupéralo aquí
        Expert expert = null;
        if (user.RoleNavigation?.Name == "Experto")
        {
            expert = await _context.Experts
                .FirstOrDefaultAsync(e => e.UserId == user.IdUser);
            if (expert == null)
            {
                TempData["Error"] = "No se encontró el registro de experto.";
                return RedirectToAction("AccessDenied", "ExpertTest");
            }
        }

        // 3) Construye los claims YA con el experto disponible
        var claims = new List<Claim>
    {
        new Claim(ClaimTypes.NameIdentifier, user.IdUser.ToString()),
        new Claim(ClaimTypes.Name,           user.Email),
        new Claim("FullName",                $"{user.Name} {user.LastName}"),
        new Claim(ClaimTypes.Role,           user.RoleNavigation?.Name ?? "SinRol"),
        new Claim("Status",                  user.Status.ToString())
    };

        if (expert != null)
        {
            claims.Add(new Claim("TestState", expert.TestState ?? ""));
            claims.Add(new Claim("TestGrade", (expert.TestGrade ?? 0).ToString()));
        }

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        var principal = new ClaimsPrincipal(identity);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            principal,
            new AuthenticationProperties { IsPersistent = false, ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(30) }
        );

        // 4) Actualiza LastAccess y redirige…
        user.LastAccess = DateTime.Now;
        await _context.SaveChangesAsync();

        var rol = user.RoleNavigation?.Name?.Trim() ?? "SinRol";

        switch (rol)
        {
            case "SuperAdmin":
                return RedirectToAction("PendingExperts", "Admin");

            case "Usuario":
                return RedirectToAction("Index", "User");

            case "Experto":
                // YA tienes 'expert' de antes
                switch (expert.TestState?.Trim().ToLower())
                {
                    case "habilitado":    // status == 2
                        return RedirectToAction("TakeTest", "ExpertTest");
                    case "reprobado":     // status == 3
                        TempData["Error"] = "No has aprobado la prueba de aptitud.";
                        return RedirectToAction("AccessDenied", "ExpertTest");
                    case "aprobado":      // status == 1
                        return RedirectToAction("Index", "Treatment");
                    default:
                        return RedirectToAction("AccessDenied", "ExpertTest");
                }

            default:
                return RedirectToAction("Index", "Home");
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        HttpContext.Session.Clear();
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

        Response.Headers["Cache-Control"] = "no-cache, no-store, must-revalidate";
        Response.Headers["Pragma"] = "no-cache";
        Response.Headers["Expires"] = "0";

        return RedirectToAction("Index", "Home");
    }
}
