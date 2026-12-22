using Microsoft.AspNetCore.Mvc;
using PersonalTravelPlan.Business.Abstractions;
using PersonalTravelPlan.Business.DTOs;

namespace PersonalTravelPlan.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CountriesController : ControllerBase {
    private readonly IReferenceDataService m_referenceDataService;

    public CountriesController(IReferenceDataService referenceDataService) {
        m_referenceDataService = referenceDataService;
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<CountryDto>>> GetCountriesAsync(
        CancellationToken cancellationToken) {
        var countries = await m_referenceDataService.GetCountriesAsync(cancellationToken);

        return Ok(countries);
    }

    [HttpGet("{id:int}/places")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<IReadOnlyList<PlaceDto>>> GetPlacesAsync(
        int id,
        CancellationToken cancellationToken) {
        var places = await m_referenceDataService.GetPlacesByCountryAsync(id, cancellationToken);

        return Ok(places);
    }
}
