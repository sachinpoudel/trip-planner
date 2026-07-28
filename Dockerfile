FROM  mcr.microsoft.com/dotnet/sdk:10.0 AS build 
WORKDIR /src

# we are copying the csproj files first to leverage Docker cache for restoring dependencies so if cs file change but csproj file doesn't change we don't need to restore dependencies again.
COPY src/TripPlannerApp.Domain/TripPlannerApp.Domain.csproj src/TripPlannerApp.Domain/
COPY src/TripPlannerApp.Application/TripPlannerApp.Application.csproj src/TripPlannerApp.Application/
COPY src/TripPlannerApp.Infrastructure/TripPlannerApp.Infrastructure.csproj src/TripPlannerApp.Infrastructure/
COPY src/TripPlannerApp.WebApi/TripPlannerApp.WebApi.csproj src/TripPlannerApp.WebApi/

#running the restore command to restore the dependencies for the project
RUN dotnet restore src/TripPlannerApp.WebApi/TripPlannerApp.WebApi.csproj

 
# copying the rest of the source code to the container and running the publish command to build the project and publish the output to the /app/publish directory in the container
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


#this is a multi-stage Dockerfile that builds and publishes a .NET application and then creates a final runtime image with the published output. The build stage uses the .NET SDK image to restore dependencies, build the project, and publish the output. The final stage uses the .NET runtime image to run the application in a production environment. It also creates a non-root user to run the application for security purposes.