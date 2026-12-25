using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Localization;
using PersonalTravelPlan.Api.ExceptionHandling;
using PersonalTravelPlan.Business.Abstractions;
using PersonalTravelPlan.Business.Exceptions;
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
                    options.InvalidModelStateResponseFactory = MvcErrorResponse.Create;
                    options.ClientErrorMapping[StatusCodes.Status415UnsupportedMediaType].Link =
                        ProblemTypes.UNSUPPORTED_MEDIA_TYPE;
                });

            services.Replace(ServiceDescriptor.Singleton<IValidationAttributeAdapterProvider, ApiValidationAttributeAdapterProvider>());
            services.AddScoped<MvcValidationErrors>();

            services.AddOptions<MvcOptions>()
                .Configure<IStringLocalizer<ApiMessages>>((options, messages) => {
                    var bindingMessages = options.ModelBindingMessageProvider;
                    bindingMessages.SetMissingRequestBodyRequiredValueAccessor(
                        () => MvcValidationErrors.MISSING_BODY_MARKER);
                    bindingMessages.SetAttemptedValueIsInvalidAccessor(
                        (value, field) => messages[nameof(ApiMessages.ModelBindingInvalidPropertyValue), value, field]);
                    bindingMessages.SetValueMustNotBeNullAccessor(
                        value => messages[nameof(ApiMessages.ModelBindingInvalidValue), value]);
                });

            return services;
        }

        public static IServiceCollection AddPersonalTravelPlanErrorHandling(
            this IServiceCollection services) {
            services.AddExceptionHandler<BusinessExceptionHandler>();
            services.AddExceptionHandler<BadHttpRequestExceptionHandler>();

            // The fallback matches any exception, so register it last.
            services.AddExceptionHandler<UnexpectedExceptionHandler>();

            services.AddProblemDetails(options => {
                options.CustomizeProblemDetails = ApiErrorResponses.LocalizeProblemDetails;
            });

            return services;
        }
    }
}
