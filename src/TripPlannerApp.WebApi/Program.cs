using Microsoft.EntityFrameworkCore;
using TripPlannerApp.Application.Extensions;
using TripPlannerApp.Infrastructure.Extensions;
using TripPlannerApp.Infrastructure.Persistence.Context;
using TripPlannerApp.WebApi.Extensions;

var builder = WebApplication.CreateBuilder(args);

builder.AddPresentation();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructure();
builder.Services.AddDatabase();



builder.Services.AddOpenApi();

var app = builder.Build();

app.UseExceptionHandler();

app.UseHttpsRedirection();
app.MapControllers();

app.MapGet("/", () => "Trip Planner API is running!");

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationContext>();
    // This will apply any pending migrations to the database automatically
    db.Database.Migrate(); 
}
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.Run();


