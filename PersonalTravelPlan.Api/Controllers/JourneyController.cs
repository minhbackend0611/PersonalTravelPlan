using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using PersonalTravelPlan.Api.Responses;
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
    public async Task<IActionResult> GetListAsync(
        [FromQuery] JourneyListRequest request,
        CancellationToken cancellationToken) {
        var journeys = await m_journeyService
            .GetJourneysAsync(request, cancellationToken);

        return Ok(ApiResponse.FromPage(journeys));
    }

    [HttpGet("count")]
    public async Task<IActionResult> GetCountAsync(
        CancellationToken cancellationToken) {
        int count = await m_journeyService
            .GetJourneyCountAsync(cancellationToken);

        return Ok(ApiResponse.From(new {
            TotalCount = count
        }));
    }

    [HttpGet("{id:int}", Name = GET_JOURNEY_BY_ID_ROUTE)]
    public async Task<IActionResult> GetByIdAsync(
        int id,
        CancellationToken cancellationToken) {
        var journey = await m_journeyService
            .GetJourneyByIdAsync(id, cancellationToken);

        return Ok(ApiResponse.From(journey));
    }

    [HttpPost]
    public async Task<IActionResult> CreateAsync(
        [FromBody]
        [Required(ErrorMessage = nameof(ApiMessages.MvcRequiredField))]
        CreateJourneyRequest request,
        CancellationToken cancellationToken) {
        var journey = await m_journeyService
            .CreateJourneyAsync(request, cancellationToken);

        return CreatedAtRoute(
            GET_JOURNEY_BY_ID_ROUTE,
            new { id = journey.Id },
            ApiResponse.From(journey));
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateAsync(
        int id,
        [FromBody]
        [Required(ErrorMessage = nameof(ApiMessages.MvcRequiredField))]
        UpdateJourneyRequest request,
        CancellationToken cancellationToken) {
        var journey = await m_journeyService
            .UpdateJourneyAsync(id, request, cancellationToken);

        return Ok(ApiResponse.From(journey));
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(
        int id,
        CancellationToken cancellationToken) {
        await m_journeyService.DeleteJourneyAsync(id, cancellationToken);

        return NoContent();
    }

    [HttpPost("bulk-delete")]
    public async Task<IActionResult> BulkDeleteAsync(
        [FromBody]
        [Required(ErrorMessage = nameof(ApiMessages.MvcRequiredField))]
        BulkDeleteJourneysRequest request,
        CancellationToken cancellationToken) {
        await m_journeyService.BulkDeleteJourneysAsync(request, cancellationToken);

        return NoContent();
    }
}
