using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using HealthGuardRwanda.Web.Models;
using HealthGuardRwanda.Web.Core.Services;

namespace HealthGuardRwanda.Web.Controllers;

public class HomeController : Controller
{
    private readonly DashboardService _dashboard;
    private readonly SeedService _seed;
    public HomeController(DashboardService dashboard, SeedService seed) { _dashboard = dashboard; _seed = seed; }

    public IActionResult Index()
    {
        ViewBag.Summary = _dashboard.Summary();
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Seed()
    {
        TempData["Message"] = _seed.Seed();
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Privacy() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() => View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}

