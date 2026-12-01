using HealthGuardRwanda.Web.Core.Data;
using HealthGuardRwanda.Web.Core.Models;

namespace HealthGuardRwanda.Web.Core.Services;

public class InsightsService
{
    private readonly AppDbContext _db;

    public InsightsService(AppDbContext db)
    {
        _db = db;
    }

    public List<CoverageRisk> CoverageRiskRadar()
    {
        var today = DateOnly.FromDateTime(DateTime.Now);
        var enrollments = _db.Enrollments.ToList();
        var verificationCounts = _db.CoverageVerifications
            .GroupBy(v => v.EnrollmentId)
            .ToDictionary(g => g.Key, g => g.Count());

        var rows = new List<CoverageRisk>();

        foreach (var citizen in _db.Citizens.OrderBy(c => c.LastName).ThenBy(c => c.FirstName))
        {
            var citizenEnrollments = enrollments.Where(e => e.CitizenId == citizen.Id).ToList();
            var active = citizenEnrollments.Where(e => e.Status != EnrollmentStatus.REJECTED).ToList();
            var signals = new List<string>();
            var score = 0;

            var duplicateYears = active.GroupBy(e => e.CoverageYear)
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .OrderBy(year => year)
                .ToList();
            if (duplicateYears.Count > 0)
            {
                score += 35;
                signals.Add($"duplicate active coverage in {string.Join(", ", duplicateYears)}");
            }

            var coveredWithoutVerification = active.Count(e =>
                e.Status == EnrollmentStatus.COVERED && !verificationCounts.ContainsKey(e.Id));
            if (coveredWithoutVerification > 0)
            {
                score += 25;
                signals.Add($"{coveredWithoutVerification} covered enrollment(s) without verification");
            }

            var verifiedWhileNotCovered = citizenEnrollments.Count(e =>
                e.Status != EnrollmentStatus.COVERED && verificationCounts.ContainsKey(e.Id));
            if (verifiedWhileNotCovered > 0)
            {
                score += 20;
                signals.Add($"{verifiedWhileNotCovered} verification(s) on non-covered enrollment(s)");
            }

            var stalePending = active.Count(e =>
                e.Status == EnrollmentStatus.PAYMENT_PENDING && e.EnrollmentDate.AddDays(30) < today);
            if (stalePending > 0)
            {
                score += 15;
                signals.Add($"{stalePending} payment(s) pending over 30 days");
            }

            if (string.IsNullOrWhiteSpace(citizen.Phone))
            {
                score += 5;
                signals.Add("missing phone");
            }

            if (string.IsNullOrWhiteSpace(citizen.Village))
            {
                score += 5;
                signals.Add("missing village");
            }

            if (score == 0)
                continue;

            rows.Add(new CoverageRisk
            {
                NationalId = citizen.NationalId,
                Citizen = $"{citizen.FirstName} {citizen.LastName}",
                Score = Math.Min(score, 100),
                ActiveEnrollments = active.Count,
                Verifications = citizenEnrollments.Sum(e =>
                    verificationCounts.TryGetValue(e.Id, out var count) ? count : 0),
                Signals = string.Join("; ", signals)
            });
        }

        return rows.OrderByDescending(r => r.Score).ThenBy(r => r.NationalId).ToList();
    }
}

