using TripPlannerApp.Domain.Options;

namespace TripPlannerApp.WebApi.Extensions;

public static class PresentationExtension
{
    public static void AddPresentation(this WebApplicationBuilder builder)
    {


        builder.Services.Configure<ConnectionStringSettings>(builder.Configuration.GetSection("ConnectionStrings"));

        builder.Services.AddControllers();
    }
}