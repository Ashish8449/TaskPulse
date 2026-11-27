FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY TaskPulse.sln ./
COPY src/TaskPulse.Domain/TaskPulse.Domain.csproj src/TaskPulse.Domain/
COPY src/TaskPulse.Application/TaskPulse.Application.csproj src/TaskPulse.Application/
COPY src/TaskPulse.Infrastructure/TaskPulse.Infrastructure.csproj src/TaskPulse.Infrastructure/
COPY src/TaskPulse.Api/TaskPulse.Api.csproj src/TaskPulse.Api/
COPY tests/TaskPulse.Application.Tests/TaskPulse.Application.Tests.csproj tests/TaskPulse.Application.Tests/
RUN dotnet restore src/TaskPulse.Api/TaskPulse.Api.csproj

COPY . .
RUN dotnet publish src/TaskPulse.Api/TaskPulse.Api.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

EXPOSE 8080

# Bind to $PORT when the host injects one (e.g. Render), otherwise default to 8080
# (what docker-compose maps). Dockerfile ENV can't expand a runtime-only variable,
# so this is done via a shell-form entrypoint instead.
ENTRYPOINT ["sh", "-c", "ASPNETCORE_URLS=http://+:${PORT:-8080} dotnet TaskPulse.Api.dll"]
