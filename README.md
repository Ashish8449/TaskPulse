# TaskPulse

A full-stack project & team collaboration platform — React 18 + TypeScript on the frontend, ASP.NET Core 8 on the backend. Teams create projects, track tasks on a Kanban board, and see changes from teammates in real time via SignalR.

## Stack

**Backend** — ASP.NET Core 8 Web API, Clean Architecture (Domain / Application / Infrastructure / Api), CQRS with MediatR, EF Core 8 + SQL Server, ASP.NET Identity, JWT access/refresh token auth, role-based authorization (Admin/Member), SignalR, xUnit + Moq + FluentAssertions.

**Frontend** — React 18, TypeScript, Vite, Redux Toolkit (session state), TanStack React Query (server state), React Router, Axios with automatic token refresh, `@microsoft/signalr`.

**Infra** — Docker Compose (SQL Server + API + web), GitHub Actions CI (build, test, Docker image build).

## Architecture

```
backend/
  src/
    TaskPulse.Domain          # Entities, enums — no external dependencies
    TaskPulse.Application     # CQRS commands/queries, MediatR handlers, DTOs, validation
    TaskPulse.Infrastructure  # EF Core DbContext, Identity, JWT token service
    TaskPulse.Api             # Controllers, SignalR hub, composition root
  tests/
    TaskPulse.Application.Tests
frontend/
  src/
    api/        # Axios client + per-resource API modules
    app/        # Redux store
    features/   # auth, projects, board (feature-sliced)
    hooks/      # useSignalR realtime hook
```

### Multi-tenancy

Every signup creates a new `Organization`. All domain data (`Project`, `BoardTask`) carries an `OrganizationId` and is scoped by an EF Core global query filter bound to the caller's JWT claims, in addition to explicit filtering in each handler — defense in depth against cross-tenant data leaks.

### Real-time updates

Task create/update/delete commands publish to a SignalR hub (`/hubs/board`) scoped to a `project-{id}` group. The frontend joins the group for the open board and merges incoming events straight into the React Query cache, so every connected teammate sees changes immediately without polling.

## Running locally

### Option A — Docker Compose (simplest)

```bash
docker compose up --build
```

- API: http://localhost:5080/swagger
- Web: http://localhost:5173

### Option B — run backend and frontend directly

Requires the .NET 8 SDK, Node 20+, and a reachable SQL Server instance.

```bash
# 1. Start SQL Server (or point ConnectionStrings:DefaultConnection in appsettings.json at your own instance)
docker run -d --name taskpulse-sql -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=YourStrong!Passw0rd" -p 1433:1433 mcr.microsoft.com/mssql/server:2022-latest

# 2. Run the API (applies EF Core migrations automatically on startup)
cd backend
dotnet run --project src/TaskPulse.Api --launch-profile http

# 3. Run the frontend
cd frontend
npm install
npm run dev
```

Then open http://localhost:5173, register a workspace, and start creating projects and tasks.

## Tests

```bash
cd backend
dotnet test
```

## API overview

All endpoints are under `/api`, JWT-protected unless noted. See `/swagger` for the full interactive spec.

| Area | Endpoints |
|---|---|
| Auth | `POST /auth/register`, `POST /auth/login`, `POST /auth/refresh`, `POST /auth/logout`, `GET /auth/me` |
| Projects | `GET/POST /projects`, `GET/PUT /projects/{id}`, `DELETE /projects/{id}` (Admin) |
| Tasks | `GET/POST /projects/{projectId}/tasks`, `GET/PUT /tasks/{id}`, `PATCH /tasks/{id}/status`, `PATCH /tasks/{id}/assign`, `DELETE /tasks/{id}` |
| Users | `GET /users`, `POST /users/invite` (Admin) |

## Notes on scope

This is a portfolio project built to demonstrate the stack end-to-end, not a production SaaS. Known simplifications: no email delivery (invited users get a temporary password back in the API response instead), no password-reset flow, and the JWT secret in `appsettings.json` is a placeholder meant to be overridden via environment variables / secrets in any real deployment.
