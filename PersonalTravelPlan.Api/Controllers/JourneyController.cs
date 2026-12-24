using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using PersonalTravelPlan.Business.Abstractions;
using PersonalTravelPlan.Business.DTOs;
using PersonalTravelPlan.Business.Localization;

namespace PersonalTravelPlan.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class JourneysController : ControllerBase {
    private const string GET_JOURNEY_BY_ID_ROUTE = "GetJourneyById";

    private readonly IJourneyService m_journeyService;

    public JourneysController(IJourneyService journeyService) {
        m_journeyService = journeyService;
    }

    [HttpGet]
    public async Task<ActionResult<JourneyListDto>> GetListAsync(
        [FromQuery] JourneyListRequest request,
        CancellationToken cancellationToken) {
        var journeys = await m_journeyService
            .GetJourneysAsync(request, cancellationToken);

        return Ok(journeys);
    }

    [HttpGet("count")]
    public async Task<IActionResult> GetCountAsync(
        CancellationToken cancellationToken) {
        int count = await m_journeyService
            .GetJourneyCountAsync(cancellationToken);

        return Ok(new {
            TotalCount = count
        });
    }

    [HttpGet("{id:int}", Name = GET_JOURNEY_BY_ID_ROUTE)]
    public async Task<ActionResult<JourneyDetailsDto>> GetByIdAsync(
        int id,
        CancellationToken cancellationToken) {
        var journey = await m_journeyService
            .GetJourneyByIdAsync(id, cancellationToken);

        return Ok(journey);
    }

    [HttpPost]
    public async Task<ActionResult<JourneyDetailsDto>> CreateAsync(
        [FromBody]
        [Required(AllowEmptyStrings = true, ErrorMessage = nameof(ApiMessages.MvcRequiredField))]
        CreateJourneyRequest request,
        CancellationToken cancellationToken) {
        var journey = await m_journeyService
            .CreateJourneyAsync(request, cancellationToken);

        return CreatedAtRoute(
            GET_JOURNEY_BY_ID_ROUTE,
            new { id = journey.Id },
            journey);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<JourneyDetailsDto>> UpdateAsync(
        int id,
        [FromBody]
        [Required(AllowEmptyStrings = true, ErrorMessage = nameof(ApiMessages.MvcRequiredField))]
        UpdateJourneyRequest request,
        CancellationToken cancellationToken) {
        var journey = await m_journeyService
            .UpdateJourneyAsync(id, request, cancellationToken);

        return Ok(journey);
    }
}
