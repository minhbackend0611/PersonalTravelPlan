namespace PersonalTravelPlan.Business.Validation;

using PersonalTravelPlan.Data.Entities;

internal static class JourneyValidationRules {
    internal static bool TryResolveEnum<TEnum>(string? value, out TEnum result) where TEnum : struct, Enum {
        return Enum.TryParse(value, ignoreCase: true, out result)
            && Enum.IsDefined(result)
            && string.Equals(
                result.ToString(),
                value,
                StringComparison.OrdinalIgnoreCase);
    }

    internal static bool IsValidAmount(decimal amount) {
        return Math.Abs(amount) < JourneyLimits.AmountExclusiveUpperBound
            && decimal.Round(amount, JourneyLimits.AMOUNT_SCALE) == amount;
    }
}
