using Microsoft.AspNetCore.Mvc;
using PersonalTravelPlan.Api.Responses;
using PersonalTravelPlan.Business.Abstractions;

namespace PersonalTravelPlan.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CountriesController : ControllerBase {
    private readonly IReferenceDataService m_referenceDataService;

    public CountriesController(IReferenceDataService referenceDataService) {
        m_referenceDataService = referenceDataService;
    }

    [HttpGet]
    public async Task<IActionResult> GetCountriesAsync(
        CancellationToken cancellationToken) {
        var countries = await m_referenceDataService.GetCountriesAsync(cancellationToken);

        return Ok(ApiResponse.From(countries));
    }

    [HttpGet("{id:int}/places")]
    public async Task<IActionResult> GetPlacesAsync(
        int id,
        CancellationToken cancellationToken) {
        var places = await m_referenceDataService.GetPlacesByCountryAsync(id, cancellationToken);

        return Ok(ApiResponse.From(places));
    }
}
