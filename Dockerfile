FROM  mcr.microsoft.com/dotnet/sdk:10.0 AS build 
WORKDIR /src

COPY src/TripPlannerApp.Domain/TripPlannerApp.Domain.csproj src/TripPlannerApp.Domain/
COPY src/TripPlannerApp.Application/TripPlannerApp.Application.csproj src/TripPlannerApp.Application/
COPY src/TripPlannerApp.Infrastructure/TripPlannerApp.Infrastructure.csproj src/TripPlannerApp.Infrastructure/
COPY src/TripPlannerApp.WebApi/TripPlannerApp.WebApi.csproj src/TripPlannerApp.WebApi/

RUN dotnet restore src/TripPlannerApp.WebApi/TripPlannerApp.WebApi.csproj

#bring the src 

COPY src/ src/ 
WORKDIR /src/src/TripPlannerApp.WebApi
RUN dotnet publish -c Release -o /app/publish --no-restore 


# final runtime image 

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS final
WORKDIR /app

RUN groupadd appgroup \
 && useradd --gid appgroup --shell /bin/bash --create-home appuser

 
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:5000 \
    ASPNETCORE_ENVIRONMENT=Production \
    DOTNET_RUNNING_IN_CONTAINER=true 

EXPOSE 5000

USER appuser

ENTRYPOINT ["dotnet", "TripPlannerApp.WebApi.dll"]