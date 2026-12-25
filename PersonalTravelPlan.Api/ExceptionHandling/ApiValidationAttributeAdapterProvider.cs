using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.Extensions.Localization;
using PersonalTravelPlan.Business.Validation;

namespace PersonalTravelPlan.Api.ExceptionHandling;

internal sealed class ApiValidationAttributeAdapterProvider : IValidationAttributeAdapterProvider {
    private readonly ValidationAttributeAdapterProvider m_defaultProvider = new();

    public IAttributeAdapter? GetAttributeAdapter(ValidationAttribute attribute, IStringLocalizer? localizer) {
        var adapter = m_defaultProvider.GetAttributeAdapter(attribute, localizer);
        // MVC's default adapter provider does not handle LengthAttribute.
        return adapter is null && attribute is not LengthAttribute
            ? null
            : new ApiValidationAttributeAdapter(attribute, adapter, localizer);
    }

    private sealed class ApiValidationAttributeAdapter(
        ValidationAttribute attribute,
        IAttributeAdapter? adapter,
        IStringLocalizer? localizer) : IAttributeAdapter {
        public void AddValidation(ClientModelValidationContext context) {
            adapter?.AddValidation(context);
        }

        public string GetErrorMessage(ModelValidationContextBase context) {
            string message = adapter?.GetErrorMessage(context)
                ?? (attribute.ErrorMessage is string key && localizer is not null
                    ? localizer[key].Value
                    : attribute.FormatErrorMessage(context.ModelMetadata.GetDisplayName()));
            ApiFieldError? error = attribute switch {
                RequiredAttribute => new(FieldErrorCodes.REQUIRED, ReadOnlyDictionary<string, object>.Empty, message),
                StringLengthAttribute length => new(FieldErrorCodes.MAX_LENGTH,
                    new Dictionary<string, object> { ["maxLength"] = length.MaximumLength }, message),
                RangeAttribute range => new(FieldErrorCodes.OUT_OF_RANGE,
                    new Dictionary<string, object> { ["min"] = range.Minimum, ["max"] = range.Maximum }, message),
                LengthAttribute length when context.ModelMetadata.ModelType == typeof(byte[])
                    && length.MinimumLength == length.MaximumLength => new(FieldErrorCodes.INVALID_BYTE_LENGTH,
                        new Dictionary<string, object> { ["expectedBytes"] = length.MaximumLength }, message),
                _ => null
            };

            return error is null
                ? message
                : context.ActionContext.HttpContext.RequestServices.GetRequiredService<MvcValidationErrors>().Register(error);
        }
    }
}
