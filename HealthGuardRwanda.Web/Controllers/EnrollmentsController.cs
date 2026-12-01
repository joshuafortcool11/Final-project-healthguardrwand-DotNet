using Microsoft.AspNetCore.Mvc;
using HealthGuardRwanda.Web.Core.Models;
using HealthGuardRwanda.Web.Core.Services;
using HealthGuardRwanda.Web.Models;

namespace HealthGuardRwanda.Web.Controllers;

public class EnrollmentsController : Controller
{
    private readonly EnrollmentService _service;
    private readonly CitizenService _citizens;
    private readonly EnrollmentOfficerService _officers;
    public EnrollmentsController(EnrollmentService service, CitizenService citizens, EnrollmentOfficerService officers)
    { _service = service; _citizens = citizens; _officers = officers; }

    private EnrollmentPageViewModel Vm(EnrollmentPageViewModel? vm = null)
    {
        vm ??= new EnrollmentPageViewModel();
        vm.Enrollments = _service.GetAll();
        vm.Citizens = _citizens.GetAll();
        vm.Officers = _officers.GetAll();
        return vm;
    }

    [HttpGet]
    public IActionResult Index() => View(Vm());

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Index(EnrollmentPageViewModel vm)
    {
        if (!ModelState.IsValid) return View(Vm(vm));
        var citizen = _citizens.FindByNationalId(vm.CitizenNationalId);
        var officer = _officers.GetAll().FirstOrDefault(o => o.Email.Equals(vm.OfficerEmail, StringComparison.OrdinalIgnoreCase));
        if (citizen == null || officer == null) { TempData["Error"] = "Citizen or officer not found."; return View(Vm(vm)); }
        var msg = _service.Save(new Enrollment { CitizenId = citizen.Id, EnrollmentOfficerId = officer.Id, EnrollmentDate = vm.EnrollmentDate, CoverageYear = vm.CoverageYear, Premium = vm.Premium });
        TempData[msg.Contains("success", StringComparison.OrdinalIgnoreCase) ? "Message" : "Error"] = msg;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult UpdateStatus(Guid id, EnrollmentStatus status)
    {
        TempData["Message"] = _service.UpdateStatus(id, status);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Delete(Guid id)
    {
        TempData["Message"] = _service.Delete(id);
        return RedirectToAction(nameof(Index));
    }
}

