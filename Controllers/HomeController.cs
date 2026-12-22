using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SVNRValidierungsTool.Models;
using System.Text.Json;
using SVNRValidierungsTool.Data;
using QRCoder;
using System.Text.Encodings.Web;
using Microsoft.EntityFrameworkCore;

namespace SVNRValidierungsTool.Controllers;

public class HomeController : Controller
{

    private readonly AppDbContext _db;

    public HomeController(AppDbContext db)
    {
        _db = db;
    }

    public IActionResult Index() => View();

    [HttpGet]
    public IActionResult SVNRForm() => View(new SVNRFormModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SVNRForm(SVNRFormModel model)
    {
        var entry = new SvnrValidation
        {
            SSN = model.SSN ?? "",
            Birthday = model.Birthday,
            IsValid = ModelState.IsValid,
            ValidatedAt = DateTime.Now
        };
        entry.QrCodeData = BuildQrPayload(entry);

        _db.SvnrValidations.Add(entry);
        await _db.SaveChangesAsync();

        if (!entry.IsValid)
        {
            return View(model);
        }

        return RedirectToAction(nameof(SvnrResult), new { id = entry.Id });
    }

    [HttpGet]
    public async Task<IActionResult> SvnrResult(int id)
    {
        var entry = await _db.SvnrValidations.FindAsync(id);
        if (entry is null)
        {
            return NotFound();
        }

        return View(new SvnrResultViewModel
        {
            Id = entry.Id,
            SSN = entry.SSN,
            Birthday = entry.Birthday,
            ValidatedAt = entry.ValidatedAt,
            IsValid = entry.IsValid,
            QrCodeBase64 = GenerateQrBase64(entry.QrCodeData)
        });
    }

    [HttpGet]
    public async Task<IActionResult> History()
    {
        var entries = await _db.SvnrValidations
            .OrderByDescending(v => v.ValidatedAt)
            .ToListAsync();

        return View(entries);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping
    };

    private static string BuildQrPayload(SvnrValidation entry) =>
        JsonSerializer.Serialize(new
        {
            svnr = entry.SSN,
            geburtsdatum = entry.Birthday?.ToString("yyyy-MM-dd"),
            validierungszeitpunkt = entry.ValidatedAt.ToString("yyyy-MM-ddTHH:mm:ss"),
            validierungsstatus = entry.IsValid ? "gültig" : "ungültig"
        }, JsonOptions);

    private static string GenerateQrBase64(string payload)
    {
        using var generator = new QRCodeGenerator();
        using var qrData = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
        return Convert.ToBase64String(new PngByteQRCode(qrData).GetGraphic(10));
    }
}
