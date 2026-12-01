using HealthGuardRwanda.Core.Services;

namespace HealthGuardRwanda.Core.Controllers;

public class InsightsController : ControllerBase
{
    private readonly InsightsService _service;

    public InsightsController(InsightsService service)
    {
        _service = service;
    }

    public ServiceResult CoverageRiskRadar() => Ok(_service.CoverageRiskRadar());
}
