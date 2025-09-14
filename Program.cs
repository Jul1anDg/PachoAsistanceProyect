using Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption.ConfigurationModel;
using Microsoft.AspNetCore.DataProtection.AuthenticatedEncryption;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pacho.Models;
using Microsoft.AspNetCore.Authentication.Cookies;
using Pacho.Services;
var builder = WebApplication.CreateBuilder(args);

// Ruta donde se guardan las claves de cifrado (no es “uploads”)
var keyRingPath = @"C:\PachoKeys"; // crea la carpeta y otorga permiso al AppPool
Directory.CreateDirectory(keyRingPath);

builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(keyRingPath))
    .ProtectKeysWithDpapi(); // en un solo servidor es suficiente

// Add services to the container.
// EmailSettings desde config + user-secrets
builder.Services.Configure<EmailSettings>(builder.Configuration.GetSection("EmailSettings"));

// Servicio de email
builder.Services.AddScoped<IEmailService, EmailService>();

builder.Services.AddDbContext<BrainPachoContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services
    .AddDataProtection()
    .UseCryptographicAlgorithms(new AuthenticatedEncryptorConfiguration
    {
        EncryptionAlgorithm = EncryptionAlgorithm.AES_256_CBC,
        ValidationAlgorithm = ValidationAlgorithm.HMACSHA256
    });

builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";
        options.LogoutPath = "/Account/Logout";
        options.AccessDeniedPath = "/Account/AccessDenied";

        options.Cookie.HttpOnly = true;
        options.Cookie.IsEssential = true;
        options.ExpireTimeSpan = TimeSpan.FromMinutes(30);
        options.SlidingExpiration = false;
    });

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new ResponseCacheAttribute
    {
        NoStore = true,
        Location = ResponseCacheLocation.None
    });
});
builder.Services.AddDistributedMemoryCache(); // Requerido para usar sesiones

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30); // Tiempo de expiración
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ActiveExpert", policy =>
        policy.RequireRole("Experto")
              .RequireAssertion(context =>
              {
                  // Asumimos que guardas el status como claim "Status" al hacer login
                  var statusClaim = context.User.FindFirst("Status")?.Value;
                  return statusClaim == "1";
              }));
});


var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");


//app.MapGet("/ping-email", async (IEmailService mail) =>
//{
//    await mail.SendAsync(
//        "juliandge@outlook.com", // Cambia por un correo tuyo
//        "Prueba SMTP",
//        "<b>Correo de prueba enviado correctamente desde Pacho</b>"
//    );
//    return Results.Ok("Correo enviado, revisa la bandeja.");
//});

app.Run();
