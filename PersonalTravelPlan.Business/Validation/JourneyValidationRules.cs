using System.ComponentModel.DataAnnotations;
using PersonalTravelPlan.Business.Localization;
using PersonalTravelPlan.Data.Entities;

namespace PersonalTravelPlan.Business.Validation;

internal static class JourneyValidationRules {
    internal static Dictionary<string, string> GetAnnotationErrors(object request) {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(request, new ValidationContext(request), results, validateAllProperties: true);

        var errors = new Dictionary<string, string>();
        foreach (var result in results) {
            foreach (string member in result.MemberNames.DefaultIfEmpty(string.Empty)) {
                errors.TryAdd(member, result.ErrorMessage ?? nameof(ApiMessages.InvalidInputValue));
            }
        }

        return errors;
    }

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
