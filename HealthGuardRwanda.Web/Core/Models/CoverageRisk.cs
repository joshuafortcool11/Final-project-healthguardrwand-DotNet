namespace HealthGuardRwanda.Web.Core.Models;

public class CoverageRisk
{
    public string NationalId { get; set; } = string.Empty;
    public string Citizen { get; set; } = string.Empty;
    public int Score { get; set; }
    public int ActiveEnrollments { get; set; }
    public int Verifications { get; set; }
    public string Signals { get; set; } = string.Empty;
}

