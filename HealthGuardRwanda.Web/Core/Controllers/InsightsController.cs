using HealthGuardRwanda.Web.Core.Services;

namespace HealthGuardRwanda.Web.Core.Controllers;

public class InsightsController : ControllerBase
{
    private readonly InsightsService _service;

    public InsightsController(InsightsService service)
    {
        _service = service;
    }

    public ServiceResult CoverageRiskRadar() => Ok(_service.CoverageRiskRadar());
}

