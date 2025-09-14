using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Pacho.Models;

public class DiseasesController : Controller
{
    private readonly BrainPachoContext _context;
    private readonly IDataProtector _protector;

    public DiseasesController(BrainPachoContext context, IDataProtectionProvider dp)
    {
        _context = context;
        _protector = dp.CreateProtector("Pacho.ProtectedImages.v1");
    }

    // GET
    public async Task<IActionResult> Index()
        => View(await _context.Diseases.ToListAsync());

    public IActionResult Create() => View(new Disease());

    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();
        var disease = await _context.Diseases.FirstOrDefaultAsync(m => m.IdDisease == id);
        if (disease == null) return NotFound();
        return View(disease);
    }

    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();
        var disease = await _context.Diseases.FindAsync(id);
        if (disease == null) return NotFound();
        return View(disease);
    }

    // POST: Create  (cifra y guarda EN BD)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Disease disease, IFormFile imageFile)
    {
        if (imageFile != null)
        {
            var okExt = new[] { ".jpg", ".jpeg", ".png" };
            var ext = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
            if (!okExt.Contains(ext))
                ModelState.AddModelError("ReferenceImage", "Solo .jpg, .jpeg o .png");
        }
        if (!ModelState.IsValid) return View(disease);

        if (imageFile != null && imageFile.Length > 0)
        {
            using var ms = new MemoryStream();
            await imageFile.CopyToAsync(ms);
            var plain = ms.ToArray();

            // 🔐 cifrar bytes completos
            var cipher = _protector.Protect(plain);
            disease.ReferenceImageEncrypted = cipher;
            disease.ReferenceImageContentType = imageFile.ContentType; // ej. image/jpeg
        }

        disease.CreationDate = DateTime.Now;
        disease.TreatmentsTotal = 0;

        _context.Add(disease);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // POST: Edit (reemplaza la imagen cifrada si suben otra)
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Disease disease, IFormFile imageFile)
    {
        if (id != disease.IdDisease) return NotFound();

        if (imageFile != null)
        {
            var okExt = new[] { ".jpg", ".jpeg", ".png" };
            var ext = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
            if (!okExt.Contains(ext))
                ModelState.AddModelError("ReferenceImage", "Solo .jpg, .jpeg o .png");
        }
        if (!ModelState.IsValid) return View(disease);

        var existing = await _context.Diseases.FindAsync(id);
        if (existing == null) return NotFound();

        existing.ScientificName = disease.ScientificName;
        existing.CommonName = disease.CommonName;
        existing.Description = disease.Description;
        existing.Symptoms = disease.Symptoms;
        existing.Conditions = disease.Conditions;
        existing.Asset = disease.Asset;

        if (imageFile != null && imageFile.Length > 0)
        {
            using var ms = new MemoryStream();
            await imageFile.CopyToAsync(ms);
            var plain = ms.ToArray();

            var cipher = _protector.Protect(plain);
            existing.ReferenceImageEncrypted = cipher;
            existing.ReferenceImageContentType = imageFile.ContentType;
        }

        _context.Update(existing);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        var disease = await _context.Diseases.FirstOrDefaultAsync(m => m.IdDisease == id);
        if (disease == null) return NotFound();
        return View(disease);
    }
    // DELETE (sin carpetas que limpiar)
    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var disease = await _context.Diseases.FindAsync(id);
        if (disease == null) return RedirectToAction(nameof(Index));

        var tratamientos = _context.Treatments.Where(t => t.DiseaseId == id);
        _context.Treatments.RemoveRange(tratamientos);

        _context.Diseases.Remove(disease);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // ====== Servir la imagen CIFRADA desde la BD ======
    [HttpGet] // [Authorize] si es sensible
    public async Task<IActionResult> Image(int id)
    {
        var disease = await _context.Diseases.FindAsync(id);
        if (disease == null || disease.ReferenceImageEncrypted == null) return NotFound();

        byte[] bytes;
        try
        {
            bytes = _protector.Unprotect(disease.ReferenceImageEncrypted);
        }
        catch
        {
            return BadRequest("No se pudo descifrar la imagen.");
        }

        var contentType = string.IsNullOrWhiteSpace(disease.ReferenceImageContentType)
            ? "image/jpeg"
            : disease.ReferenceImageContentType;

        // Anti-cache (opcional)
        Response.Headers.CacheControl = "no-store, no-cache, must-revalidate, max-age=0";
        Response.Headers.Pragma = "no-cache";
        Response.Headers.Expires = "0";

        return File(bytes, contentType);
    }
}
