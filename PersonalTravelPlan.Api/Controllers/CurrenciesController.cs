using Microsoft.AspNetCore.Mvc;
using PersonalTravelPlan.Business.Abstractions;
using PersonalTravelPlan.Business.DTOs;

namespace PersonalTravelPlan.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CurrenciesController : ControllerBase {
    private readonly IReferenceDataService m_referenceDataService;

    public CurrenciesController(IReferenceDataService referenceDataService) {
        m_referenceDataService = referenceDataService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CurrencyDto>>> GetCurrenciesAsync(
        CancellationToken cancellationToken) {
        var currencies = await m_referenceDataService.GetCurrenciesAsync(cancellationToken);

        return Ok(currencies);
    }
}
