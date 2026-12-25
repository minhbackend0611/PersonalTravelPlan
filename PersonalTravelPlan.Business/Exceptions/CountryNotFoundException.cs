using System.Net;
using PersonalTravelPlan.Business.Localization;

namespace PersonalTravelPlan.Business.Exceptions;

public sealed class CountryNotFoundException : BusinessException {
    public CountryNotFoundException(int countryId)
        : base(
            HttpStatusCode.NotFound,
            ProblemTypes.COUNTRY_NOT_FOUND,
            nameof(ApiMessages.NotFound),
            $"Country {countryId} was not found.",
            detailKey: nameof(ApiMessages.CountryNotFound)) {
        CountryId = countryId;
    }

    public int CountryId {
        get;
    }
}
