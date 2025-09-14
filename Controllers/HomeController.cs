using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Diagnostics;
using Pacho.Models;

namespace Pacho.Controllers
{
    public class HomeController : Controller
    {
        public HomeController()
        {
        }

        [AllowAnonymous]
        public async Task<IActionResult> Index(bool logout = false)
        {
            if (logout)
            {
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
                HttpContext.Session.Clear();
                return RedirectToAction("Index");
            }

            if (User.Identity.IsAuthenticated)
            {
                if (User.IsInRole("SuperAdmin"))
                    return RedirectToAction("PendingExperts", "Admin");

                if (User.IsInRole("Usuario"))
                    return RedirectToAction("Index", "User");

                // Experto puede ver el Home si desea, no se redirige automáticamente
            }

            return View();
        }

        [AllowAnonymous]
        public IActionResult BotPresentation()
        {
            return View();
        }

        [AllowAnonymous]
        public IActionResult Privacy()
        {
            return View();
        }
        [AllowAnonymous]
        public IActionResult OurTeam()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
