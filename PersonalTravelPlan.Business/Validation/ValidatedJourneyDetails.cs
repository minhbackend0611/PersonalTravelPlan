using PersonalTravelPlan.Data.Enums;

namespace PersonalTravelPlan.Business.Validation;

internal sealed record ValidatedJourneyDetails(
    string Name,
    string Description,
    int CountryId,
    DateOnly StartDate,
    DateOnly? EndDate,
    int? CurrencyId,
    decimal? Amount,
    int? DurationDays,
    int? DurationNights,
    JourneyStatus Status,
    IReadOnlySet<int> PlaceIds);
