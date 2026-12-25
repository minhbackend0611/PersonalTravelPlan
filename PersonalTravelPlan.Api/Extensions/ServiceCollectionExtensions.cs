using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PersonalTravelPlan.Api.ExceptionHandling;
using PersonalTravelPlan.Business.Abstractions;
using PersonalTravelPlan.Business.Errors;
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

        public static IServiceCollection AddPersonalTravelPlanControllers(
            this IServiceCollection services) {
            services.AddControllers()
                .AddJsonOptions(options => {
                    options.AllowInputFormatterExceptionMessages = false;
                })
                .ConfigureApiBehaviorOptions(options => {
                    var defaultResponseFactory = options.InvalidModelStateResponseFactory;
                    options.InvalidModelStateResponseFactory = context => {
                        ApiErrorResponses.NormalizeInputErrors(context);
                        return defaultResponseFactory(context);
                    };
                });

            services.Configure<MvcOptions>(options => {
                var bindingMessages = options.ModelBindingMessageProvider;
                bindingMessages.SetMissingRequestBodyRequiredValueAccessor(
                    () => ErrorMessages.REQUEST_BODY_REQUIRED);
                bindingMessages.SetAttemptedValueIsInvalidAccessor(
                    (value, field) => string.Format(
                        CultureInfo.InvariantCulture, ErrorMessages.MODEL_BINDING_INVALID_PROPERTY_VALUE, value, field));
                bindingMessages.SetValueMustNotBeNullAccessor(
                    value => string.Format(
                        CultureInfo.InvariantCulture, ErrorMessages.MODEL_BINDING_INVALID_VALUE, value));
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
                options.CustomizeProblemDetails = ApiErrorResponses.ApplyProblemMessages;
            });

            return services;
        }
    }
}
