# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["forkchop/Authentication/Authentication.Api/Authentication.Api.csproj", "forkchop/Authentication/Authentication.Api/"]
COPY ["forkchop/Framework/Framework.Authentication/Framework.Authentication.csproj", "forkchop/Framework/Framework.Authentication/"]
COPY ["forkchop/Authentication/Authentication.Application/Authentication.Application.csproj", "forkchop/Authentication/Authentication.Application/"]
COPY ["forkchop/Framework/Framework.Contracts/Framework.Contracts.csproj", "forkchop/Framework/Framework.Contracts/"]
COPY ["forkchop/Authentication/Authentication.Domain/Authentication.Domain.csproj", "forkchop/Authentication/Authentication.Domain/"]
COPY ["forkchop/Framework/Framework.Infrastructure/Framework.Infrastructure.csproj", "forkchop/Framework/Framework.Infrastructure/"]
COPY ["forkchop/Authentication/Authentication.Infrastructure/Authentication.Infrastructure.csproj", "forkchop/Authentication/Authentication.Infrastructure/"]
RUN dotnet restore "./forkchop/Authentication/Authentication.Api/Authentication.Api.csproj"
COPY . .
WORKDIR "/src/forkchop/Authentication/Authentication.Api"
RUN dotnet build "./Authentication.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Authentication.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Authentication.Api.dll"]