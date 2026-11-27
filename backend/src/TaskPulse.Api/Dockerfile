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

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "TaskPulse.Api.dll"]
