using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;
using PersonalTravelPlan.Api.ExceptionHandling;
using PersonalTravelPlan.Api.Responses;
using PersonalTravelPlan.Business.Abstractions;
using PersonalTravelPlan.Business.Localization;
using PersonalTravelPlan.Business.Mappings;
using PersonalTravelPlan.Business.Services;
using PersonalTravelPlan.Business.Validation;
using PersonalTravelPlan.Data;
using PersonalTravelPlan.Data.Abstractions;
using PersonalTravelPlan.Data.Repositories;

namespace PersonalTravelPlan.Api.Extensions {
    public static class ServiceCollectionExtensions {
        public static IServiceCollection AddPersonalTravelPlanServices(
            this IServiceCollection services,
            IConfiguration configuration) {

            string connectionString = configuration
                .GetConnectionString("PersonalTravelPlan")
                ?? throw new InvalidOperationException(
                    "Connection string 'PersonalTravelPlan' is missing.");

            services.AddDbContext<AppDbContext>(options => {
                options.UseSqlServer(connectionString);
            });

            services.AddScoped<IUnitOfWork>(provider =>
                provider.GetRequiredService<AppDbContext>());

            services.AddScoped<IJourneyRepository, JourneyRepository>();

            services.AddScoped<IJourneyService, JourneyService>();
            services.AddScoped<JourneyWriteValidator>();

            services.AddScoped<IReferenceDataRepository, ReferenceDataRepository>();
            services.AddAutoMapper(options => {
                options.AddProfile<ReferenceDataMappingProfile>();
                options.AddProfile<JourneyMappingProfile>();
            });
            services.AddScoped<IReferenceDataService, ReferenceDataService>();

            return services;
        }

        public static IServiceCollection AddPersonalTravelPlanLocalization(
            this IServiceCollection services) {
            services.AddLocalization();

            services.Configure<RequestLocalizationOptions>(options => {
                options.SetDefaultCulture("en")
                    .AddSupportedCultures("en", "fr")
                    .AddSupportedUICultures("en", "fr");
                options.RequestCultureProviders = [new AcceptLanguageHeaderRequestCultureProvider()];
            });

            return services;
        }

        public static IServiceCollection AddPersonalTravelPlanControllers(
            this IServiceCollection services) {
            services.AddControllers()
                .AddDataAnnotationsLocalization(options => {
                    options.DataAnnotationLocalizerProvider = (_, factory) =>
                        factory.Create(typeof(ApiMessages));
                })
                .AddJsonOptions(options => {
                    options.AllowInputFormatterExceptionMessages = false;
                })
                .ConfigureApiBehaviorOptions(options => {
                    var defaultResponseFactory = options.InvalidModelStateResponseFactory;
                    options.InvalidModelStateResponseFactory = context => {
                        ApiErrorResponses.LocalizeInputErrors(context);
                        return defaultResponseFactory(context);
                    };
                });

            services.AddOptions<MvcOptions>()
                .Configure<IStringLocalizer<ApiMessages>>((options, messages) => {
                    var bindingMessages = options.ModelBindingMessageProvider;
                    bindingMessages.SetMissingRequestBodyRequiredValueAccessor(
                        () => messages[nameof(ApiMessages.RequestBodyRequired)]);
                    bindingMessages.SetAttemptedValueIsInvalidAccessor(
                        (value, field) => messages[nameof(ApiMessages.ModelBindingInvalidPropertyValue), value, field]);
                    bindingMessages.SetValueMustNotBeNullAccessor(
                        value => messages[nameof(ApiMessages.ModelBindingInvalidValue), value]);
                });

            return services;
        }

        public static IServiceCollection AddPersonalTravelPlanErrorHandling(
            this IServiceCollection services) {
            services.AddExceptionHandler<JourneyListQueryExceptionHandler>();
            services.AddExceptionHandler<JourneyValidationExceptionHandler>();
            services.AddExceptionHandler<JourneyNotFoundExceptionHandler>();
            services.AddExceptionHandler<JourneyVersionMismatchExceptionHandler>();
            services.AddExceptionHandler<CountryNotFoundExceptionHandler>();
            services.AddExceptionHandler<BadHttpRequestExceptionHandler>();

            // This handler matches every exception type, so it must be registered last.
            services.AddExceptionHandler<UnexpectedExceptionHandler>();

            services.AddProblemDetails(options => {
                options.CustomizeProblemDetails = ApiErrorResponses.LocalizeProblemDetails;
            });
            // If the default writers decline the Accept header, keep the existing JSON fallback.
            services.AddSingleton<IProblemDetailsWriter, FallbackProblemDetailsWriter>();

            return services;
        }
    }
}
