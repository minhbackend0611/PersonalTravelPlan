using Microsoft.AspNetCore.Mvc;
using PersonalTravelPlan.Api.Responses;
using PersonalTravelPlan.Business.Abstractions;

namespace PersonalTravelPlan.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CurrenciesController : ControllerBase {
    private readonly IReferenceDataService m_referenceDataService;

    public CurrenciesController(IReferenceDataService referenceDataService) {
        m_referenceDataService = referenceDataService;
    }

    [HttpGet]
    public async Task<IActionResult> GetCurrenciesAsync(
        CancellationToken cancellationToken) {
        var currencies = await m_referenceDataService.GetCurrenciesAsync(cancellationToken);

        return Ok(ApiResponse.From(currencies));
    }
}
