# ---- build ----
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Restore first, using only project files, so the restore layer is cached between code changes.
COPY Directory.Build.props ./
COPY src/MapApp.Domain/MapApp.Domain.csproj src/MapApp.Domain/
COPY src/MapApp.Application/MapApp.Application.csproj src/MapApp.Application/
COPY src/MapApp.Infrastructure/MapApp.Infrastructure.csproj src/MapApp.Infrastructure/
COPY src/MapApp.Api/MapApp.Api.csproj src/MapApp.Api/
RUN dotnet restore src/MapApp.Api/MapApp.Api.csproj

COPY src/ src/
RUN dotnet publish src/MapApp.Api/MapApp.Api.csproj -c Release -o /app --no-restore

# ---- run ----
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
USER app
ENTRYPOINT ["dotnet", "MapApp.Api.dll"]
