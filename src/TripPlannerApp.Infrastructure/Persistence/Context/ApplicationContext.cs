using Microsoft.EntityFrameworkCore;
using TripPlannerApp.Domain.Entites;

namespace TripPlannerApp.Infrastructure.Persistence.Context;


public class ApplicationContext(DbContextOptions<ApplicationContext> options) : DbContext(options)
{

 internal DbSet<Transportation> Transportations => Set<Transportation>();
 internal DbSet<Route> Routes => Set<Route>();
 internal DbSet<CostEstimate> CostEstimates => Set<CostEstimate>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {


        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationContext).Assembly);
    }
}