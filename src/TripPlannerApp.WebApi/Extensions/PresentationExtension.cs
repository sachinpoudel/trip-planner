using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TripPlannerApp.Domain.Options;
using TripPlannerApp.WebApi.ExceptionHandling;

namespace TripPlannerApp.WebApi.Extensions;

public static class PresentationExtension
{
    public static void AddPresentation(this WebApplicationBuilder builder)
    {
        builder.Services.Configure<ConnectionStringSettings>(builder.Configuration.GetSection("ConnectionStrings"));
        builder.Services.Configure<GoogleMapSettings>(builder.Configuration.GetSection(GoogleMapSettings.SectionName));
        builder.Services.Configure<OpenMeteoSettings>(builder.Configuration.GetSection("OpenMeteoConfig"));
        builder.Services.AddControllers();

        builder.Services.AddProblemDetails(options =>
        {
            options.CustomizeProblemDetails = context =>
            {
                context.ProblemDetails.Instance ??= context.HttpContext.Request.Path;
                context.ProblemDetails.Extensions["traceId"] =
                    Activity.Current?.Id ?? context.HttpContext.TraceIdentifier;
            };
        });

        builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
    }
}