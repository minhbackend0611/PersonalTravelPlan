using System.Globalization;
using PersonalTravelPlan.Business.Errors;
using PersonalTravelPlan.Data.Entities;
using PersonalTravelPlan.Data.Enums;

namespace PersonalTravelPlan.Business.Validation;

internal static class JourneyValidationRules {
    internal static string InvalidAmountMessage {
        get;
    } = string.Format(
        CultureInfo.InvariantCulture, ErrorMessages.INVALID_AMOUNT,
        JourneyLimits.AMOUNT_INTEGER_DIGITS, JourneyLimits.AMOUNT_SCALE);

    internal static string InvalidStatusMessage {
        get;
    } = FormatInvalidStatusMessage();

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

    private static string FormatInvalidStatusMessage() {
        string[] names = Enum.GetNames<JourneyStatus>();
        string choices = names.Length switch {
            1 => names[0],
            2 => $"{names[0]} or {names[1]}",
            _ => $"{string.Join(", ", names[..^1])}, or {names[^1]}"
        };
        return string.Format(CultureInfo.InvariantCulture, ErrorMessages.INVALID_JOURNEY_STATUS, choices);
    }
}
