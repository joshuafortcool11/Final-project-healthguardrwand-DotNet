using Microsoft.AspNetCore.Mvc;
using HealthGuardRwanda.Web.Core.Data;

namespace HealthGuardRwanda.Web.Controllers;

public class DatabaseController : Controller
{
    private readonly AppDbContext _db;
    public DatabaseController(AppDbContext db) { _db = db; }
    public async Task<IActionResult> TestConnection()
    {
        var can = await _db.Database.CanConnectAsync();
        return Content(can ? "Successfully connected to HealthGuard Rwanda database!" : "Database connection failed.");
    }
}

