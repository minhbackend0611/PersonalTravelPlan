using System.Net;
using PersonalTravelPlan.Business.Errors;

namespace PersonalTravelPlan.Business.Exceptions;

public sealed class CountryNotFoundException : BusinessException {
    public CountryNotFoundException(int countryId)
        : base(
            HttpStatusCode.NotFound,
            ErrorMessages.NOT_FOUND,
            $"Country {countryId} was not found.",
            detail: ErrorMessages.COUNTRY_NOT_FOUND) {
        CountryId = countryId;
    }

    public int CountryId {
        get;
    }
}
