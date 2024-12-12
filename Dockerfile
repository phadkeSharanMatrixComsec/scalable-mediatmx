# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER root
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["src/services/MediaManager/Presantation/Presantation.csproj", "src/services/MediaManager/Presantation/"]
COPY ["src/common/Lib/Lib.csproj", "src/common/Lib/"]
COPY ["src/services/MediaManager/Application/Application.csproj", "src/services/MediaManager/Application/"]
COPY ["src/services/MediaManager/Infrastructure/Infrastructure.csproj", "src/services/MediaManager/Infrastructure/"]
COPY ["src/services/MediaManager/Domain/Domain.csproj", "src/services/MediaManager/Domain/"]
RUN dotnet restore "./src/services/MediaManager/Presantation/Presantation.csproj"
COPY . .
WORKDIR "/src/src/services/MediaManager/Presantation"
RUN dotnet build "./Presantation.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Presantation.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY ./company.crt /usr/local/share/ca-certificates/
RUN apt-get update && \
    apt-get install -y ca-certificates curl wget && \
    update-ca-certificates
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Presantation.dll"]