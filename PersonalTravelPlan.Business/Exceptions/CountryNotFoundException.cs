namespace PersonalTravelPlan.Business.Exceptions;

public sealed class CountryNotFoundException : Exception {
    public CountryNotFoundException(int countryId)
        : base($"Country {countryId} was not found.") {
        CountryId = countryId;
    }

    public int CountryId {
        get;
    }
}
