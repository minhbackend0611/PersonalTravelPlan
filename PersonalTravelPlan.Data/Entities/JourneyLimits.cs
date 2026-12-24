using System.Numerics;

namespace PersonalTravelPlan.Data.Entities;

public static class JourneyLimits {
    public const int NAME_MAX_LENGTH = 200;
    public const int DESCRIPTION_MAX_LENGTH = 2000;
    public const int STATUS_MAX_LENGTH = 20;
    public const int AMOUNT_PRECISION = 18;
    public const int AMOUNT_SCALE = 2;
    public const int AMOUNT_INTEGER_DIGITS = AMOUNT_PRECISION - AMOUNT_SCALE;
    public const int MAX_DAY_NIGHT_DIFFERENCE = 1;

    public static decimal AmountExclusiveUpperBound {
        get;
    } = (decimal)BigInteger.Pow(10, AMOUNT_INTEGER_DIGITS);
}
