using System.ComponentModel.DataAnnotations;
using HealthGuardRwanda.Web.Core.Models;

namespace HealthGuardRwanda.Web.Models;

public class CitizenPageViewModel
{
    public Citizen Citizen { get; set; } = new();
    public List<Citizen> Citizens { get; set; } = new();
    public bool IsEditing { get; set; }
}

public class EnrollmentPageViewModel
{
    [Required] public string CitizenNationalId { get; set; } = "";
    [Required] public string OfficerEmail { get; set; } = "";
    [Required] public DateOnly EnrollmentDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    [Range(2000, 2100)] public int CoverageYear { get; set; } = DateTime.Today.Year;
    [Range(0, int.MaxValue)] public int Premium { get; set; } = 3000;
    public Guid? Id { get; set; }
    public bool IsEditing { get; set; }
    public List<Enrollment> Enrollments { get; set; } = new();
    public List<Citizen> Citizens { get; set; } = new();
    public List<EnrollmentOfficer> Officers { get; set; } = new();
}

