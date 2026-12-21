using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SVNRValidierungsTool.Models;
using System.Text.Json;
using QRCoder;

namespace SVNRValidierungsTool.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [HttpGet]
    public IActionResult SVNRForm() => View(new SVNRFormModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Svnr(SVNRFormModel model) {
        if (!ModelState.IsValid) {
            return View(model);
        }

        var result = new SvnrResultViewModel
        {
            SocialSecurityNumber = model.SSN,
            Birthday = model.Birthday!.Value,
            ValidatedAt = DateTimeOffset.Now,
            Status = "valid"
        };

        string payload = JsonSerializer.Serialize(new
        {
            svnr = result.SocialSecurityNumber,
            geburtsdatum = result.Birthday.ToString("yyyy-MM-dd"),
            validierungszeitpunkt = result.ValidatedAt.ToString("yyyy-MM-ddTHH:mm:sszzz"),
            validierungsstatus = result.Status
        });

        using var generator = new QRCodeGenerator();
        using var qrData = generator.CreateQrCode(payload, QRCodeGenerator.ECCLevel.Q);
        byte[] png = new PngByteQRCode(qrData).GetGraphic(10);

        result.QrCodeBase64 = Convert.ToBase64String(png);

        return View("SvnrResult", result);
    }
}
