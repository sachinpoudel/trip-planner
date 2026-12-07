# AGENTS.md — TripPlanner

## 1. Project Overview

TripPlanner is a trip-planning application.

The backend is built with ASP.NET Core Web API and .NET, following Clean Architecture principles with CQRS and MediatR.

The React frontend has not been built yet.

The goal is to develop this project as a maintainable, real-world application. Prefer understanding existing code and design decisions before introducing new abstractions or dependencies.

## 2. Technology Stack

### Backend
- C#
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL / Npgsql
- MediatR
- Dependency Injection
- HttpClient / typed HTTP clients

### External Services
- OSRM — route calculation
- Open-Meteo — weather forecasts
- Google Places API (New) — nearby places

### Frontend
- React — planned, not implemented yet.

Do not assume frontend libraries or architecture have been selected.

## 3. Solution Structure

The solution currently contains four projects:

- `TripPlannerApp.Domain`
  - Domain entities
  - Enums
  - Value objects
  - Domain-level concepts

- `TripPlannerApp.Application`
  - Use cases
  - CQRS queries and commands
  - MediatR handlers
  - DTOs
  - Service and repository abstractions
  - Application business logic

- `TripPlannerApp.Infrastructure`
  - EF Core persistence
  - PostgreSQL configuration
  - Repository implementations
  - External API integrations
  - Typed HttpClient registrations

- `TripPlannerApp.WebApi`
  - API controllers
  - Application startup
  - Dependency injection composition
  - Middleware and HTTP configuration

Respect the existing project boundaries.

## 4. Architecture Rules

Follow these dependency principles:

- Domain must not depend on Application, Infrastructure, or WebApi.
- Application may depend on Domain.
- Infrastructure implements abstractions defined by Application and uses Domain.
- WebApi is the presentation/composition layer and connects Application and Infrastructure.

Additional rules:

- Keep business rules out of controllers.
- Keep controllers thin.
- Use MediatR for existing CQRS request handling patterns.
- Keep external API implementation details in Infrastructure.
- Define abstractions in the appropriate inner layer.
- Avoid unnecessary generic repositories and abstractions.
- Do not introduce a new architectural pattern without explaining why it is needed.

## 5. Existing Trip Planning Flow

The current primary endpoint is:

`GET /api/trips/plan`

The request flow is:

`TripsController → TripQuery → TripQueryHandler`

The handler currently coordinates:

1. Route calculation through `IRouteService` / OSRM.
2. Transportation lookup through `ITransportationRepository`.
3. Weather retrieval through `IWeatherService` / Open-Meteo.
4. Nearby places retrieval through `IPlacesService` / Google Places.
5. Cost calculation through `CostEstimationService`.
6. Construction of the trip planning response.

The response includes route information, distance, estimated duration, encoded polyline, weather, nearby attractions, and estimated cost.

Understand the existing implementation before changing this flow.

## 6. Current Project Limitations

The following were identified during a repository review. Verify them against the current code before acting:

- No React frontend currently exists.
- No test project currently exists.
- Trip planning currently calculates results without persisting trips.
- Authentication and authorization are not implemented.
- OSRM currently uses the driving profile.
- Vehicle-specific routing is not implemented.
- Cost estimation currently focuses on fuel.
- Some database entities and configurations appear incomplete or unused.
- External integrations need better error handling and resilience.
- Input validation and global exception handling need improvement.
- CORS needs to be configured before connecting a separate React frontend.

Do not assume these issues have already been fixed or remain unchanged. Inspect the current code first.

## 7. Coding Standards

- Follow existing naming conventions.
- Prefer readable, maintainable code over clever abstractions.
- Use asynchronous APIs for I/O operations.
- Pass CancellationToken through asynchronous application and infrastructure operations where appropriate.
- Use constructor injection.
- Use structured logging instead of string interpolation.
- Keep configuration outside hardcoded business logic where appropriate.
- Validate user input at the application/API boundary.
- Handle external API failures explicitly.
- Avoid unnecessary NuGet packages.
- Avoid duplicate implementations.
- Do not introduce breaking API changes without explaining their impact.

## 8. Entity Framework Core

- Inspect existing entity configurations before modifying entities.
- Follow existing EF Core mapping conventions.
- Do not modify migrations manually unless there is a clear reason.
- When schema changes are required, explain the migration impact.
- Do not run database migrations against an unknown or production database.
- Preserve existing seed data and relationships unless the task requires changes.

## 9. External API Integrations

For OSRM, Open-Meteo, and Google Places:

- Reuse existing typed HttpClient registrations and service abstractions.
- Do not create duplicate HttpClient configurations.
- Handle unsuccessful HTTP responses.
- Consider timeouts, retries, and appropriate resilience policies.
- Do not log API keys, secrets, or sensitive request data.
- Do not silently hide unexpected integration failures.
- Keep provider-specific response models inside Infrastructure where possible.

## 10. Agent Workflow

Before implementing a task:

1. Inspect the relevant files.
2. Understand the existing implementation.
3. Identify affected projects and dependencies.
4. Explain the proposed solution.
5. Identify risks and potential breaking changes.

For implementation:

1. Work only on the requested task.
2. Make the smallest reasonable changes.
3. Reuse existing patterns where appropriate.
4. Avoid unrelated refactoring.
5. Do not overwrite existing work without checking it.

After implementation:

1. Build the affected projects or solution.
2. Run relevant tests if available.
3. Explain exactly what changed.
4. List files modified.
5. Report build and test results honestly.
6. Mention anything that still needs manual verification.

For multi-file, architectural, database, or potentially destructive changes, present a plan and wait for approval before implementation.

Do not claim a task is complete if it has not been verified.

## 11. Git and Safety

- Never delete files or migrations without explicit approval.
- Never reset, force-push, or rewrite Git history.
- Never commit or push unless explicitly requested.
- Never modify secrets or environment files unnecessarily.
- Never expose credentials in logs or generated documentation.
- Check Git status before making changes.
- Preserve unrelated user modifications.

## 12. Communication

When explaining a solution:

- Explain why a change is needed.
- Explain where it belongs architecturally.
- Prefer practical explanations over unnecessary theory.
- Mention trade-offs when multiple approaches are reasonable.
- Do not invent existing classes, methods, endpoints, or configurations.
- If information is missing, inspect the repository or ask before assuming.

The objective is not simply to generate code. The objective is to improve TripPlanner while helping the developer understand the engineering decisions behind each change.