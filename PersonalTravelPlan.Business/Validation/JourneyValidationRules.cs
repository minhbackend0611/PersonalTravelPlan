using PersonalTravelPlan.Business.Localization;
using PersonalTravelPlan.Data.Entities;
using PersonalTravelPlan.Data.Enums;

namespace PersonalTravelPlan.Business.Validation;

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

    internal static FieldValidationError InvalidAmount() {
        return new FieldValidationError(
            FieldErrorCodes.INVALID_AMOUNT_PRECISION,
            nameof(ApiMessages.InvalidAmount),
            new Dictionary<string, object> {
                ["maxIntegerDigits"] = JourneyLimits.AMOUNT_INTEGER_DIGITS,
                ["maxFractionDigits"] = JourneyLimits.AMOUNT_SCALE
            });
    }

    internal static FieldValidationError InvalidStatus() {
        return new FieldValidationError(
            FieldErrorCodes.INVALID_CHOICE,
            nameof(ApiMessages.InvalidJourneyStatus),
            new Dictionary<string, object> { ["allowedValues"] = Enum.GetNames<JourneyStatus>() });
    }
}
