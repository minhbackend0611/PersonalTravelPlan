namespace PersonalTravelPlan.Business.Validation;

internal static class JourneyValidationRules {
    private const decimal MAX_AMOUNT = 9999999999999999.99m;

    internal static bool TryResolveEnum<TEnum>(string? value, out TEnum result) where TEnum : struct, Enum {
        return Enum.TryParse(value, ignoreCase: true, out result)
            && Enum.IsDefined(result)
            && string.Equals(
                result.ToString(),
                value,
                StringComparison.OrdinalIgnoreCase);
    }

    internal static bool IsValidAmount(decimal amount) {
        return Math.Abs(amount) <= MAX_AMOUNT && decimal.Round(amount, 2) == amount;
    }
}
