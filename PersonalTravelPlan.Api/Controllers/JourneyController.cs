using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Net.Http.Headers;
using PersonalTravelPlan.Business.Abstractions;
using PersonalTravelPlan.Business.DTOs;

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
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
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
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<JourneyDetailsDto>> GetByIdAsync(
        int id,
        CancellationToken cancellationToken) {
        var journey = await m_journeyService
            .GetJourneyByIdAsync(id, cancellationToken);

        Response.Headers.ETag = $"\"{journey.RowVersion}\"";

        return Ok(journey);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<JourneyDetailsDto>> CreateAsync(
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Disallow)]
        CreateJourneyRequest? request,
        CancellationToken cancellationToken) {
        ArgumentNullException.ThrowIfNull(request);

        var journey = await m_journeyService
            .CreateJourneyAsync(request, cancellationToken);

        Response.Headers.ETag = $"\"{journey.RowVersion}\"";

        return CreatedAtRoute(
            GET_JOURNEY_BY_ID_ROUTE,
            new { id = journey.Id },
            journey);
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status412PreconditionFailed)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status428PreconditionRequired)]
    public async Task<ActionResult<JourneyDetailsDto>> UpdateAsync(
        int id,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Disallow)]
        UpdateJourneyRequest? request,
        CancellationToken cancellationToken) {
        ArgumentNullException.ThrowIfNull(request);

        var expectedVersions = ReadIfMatchVersions();
        var journey = await m_journeyService
            .UpdateJourneyAsync(id, request, expectedVersions, cancellationToken);

        Response.Headers.ETag = $"\"{journey.RowVersion}\"";

        return Ok(journey);
    }

    private string[] ReadIfMatchVersions() {
        if (!Request.Headers.TryGetValue(HeaderNames.IfMatch, out var values)) {
            throw new BadHttpRequestException(
                "If-Match is required to update a journey.",
                StatusCodes.Status428PreconditionRequired);
        }

        if (!EntityTagHeaderValue.TryParseStrictList(values, out var tags)
            || tags.Count == 0
            || tags.Any(tag => tag.Equals(EntityTagHeaderValue.Any))) {
            throw new BadHttpRequestException(
                "If-Match must contain one or more explicit entity tags.",
                StatusCodes.Status400BadRequest);
        }

        return tags
            .Where(tag => !tag.IsWeak)
            .Select(tag => tag.Tag.Value![1..^1])
            .ToArray();
    }
}
