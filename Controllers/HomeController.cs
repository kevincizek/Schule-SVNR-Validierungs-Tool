using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SVNRValidierungsTool.Models;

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
    public IActionResult SVNRForm(SVNRFormModel model)
    {

        var today = DateOnly.FromDateTime(DateTime.Today);

        if (model.Birthday > today)
        {
            ModelState.AddModelError(nameof(model.Birthday), "Birthday can't be in the future");
        }

        if (model.Birthday < today.AddYears(-120))
        {
            ModelState.AddModelError(nameof(model.Birthday), "Please enter a valid date of birth");
        }

        if (!ModelState.IsValid)
        {
            return View(model);
        }
        return RedirectToAction(nameof(Index));
    }
}
