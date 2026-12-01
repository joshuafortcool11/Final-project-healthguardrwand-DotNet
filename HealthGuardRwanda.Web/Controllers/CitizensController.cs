using Microsoft.AspNetCore.Mvc;
using HealthGuardRwanda.Web.Core.Models;
using HealthGuardRwanda.Web.Core.Services;
using HealthGuardRwanda.Web.Models;

namespace HealthGuardRwanda.Web.Controllers;

public class CitizensController : Controller
{
    private readonly CitizenService _service;
    public CitizensController(CitizenService service) { _service = service; }

    [HttpGet]
    public IActionResult Index() => View(new CitizenPageViewModel { Citizens = _service.GetAll() });

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Index(CitizenPageViewModel vm)
    {
        if (!ModelState.IsValid) { vm.Citizens = _service.GetAll(); return View(vm); }
        TempData["Message"] = _service.Save(vm.Citizen);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(Guid id)
    {
        var citizen = _service.GetById(id);
        if (citizen == null) { TempData["Error"] = "Citizen not found."; return RedirectToAction(nameof(Index)); }
        return View("Index", new CitizenPageViewModel { Citizen = citizen, Citizens = _service.GetAll(), IsEditing = true });
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(CitizenPageViewModel vm)
    {
        if (!ModelState.IsValid) { vm.IsEditing = true; vm.Citizens = _service.GetAll(); return View("Index", vm); }
        TempData["Message"] = _service.Update(vm.Citizen.Id, vm.Citizen);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Delete(Guid id)
    {
        TempData["Message"] = _service.Delete(id);
        return RedirectToAction(nameof(Index));
    }
}

