using TripPlannerApp.Domain.Options;

namespace TripPlannerApp.WebApi.Extensions;

public static class PresentationExtension
{
    public static void AddPresentation(this WebApplicationBuilder builder)
    {


        builder.Services.Configure<ConnectionStringSettings>(builder.Configuration.GetSection("ConnectionStrings"));
        builder.Services.Configure<GoogleMapSettings>(builder.Configuration.GetSection(GoogleMapSettings.SectionName));
        builder.Services.Configure<OpenMeteoSettings>(builder.Configuration.GetSection(OpenMeteoSettings.SectionName));
        builder.Services.AddControllers();
    }
}