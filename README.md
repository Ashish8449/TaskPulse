# TaskPulse

A full-stack project & team collaboration platform — React 18 + TypeScript on the frontend, ASP.NET Core 8 on the backend. Teams create projects, track tasks on a Kanban board, and see changes from teammates in real time via SignalR.

## Live demo

- **App:** https://taskpulse-web.onrender.com
- **API / Swagger:** https://taskpulse-api-dvan.onrender.com/swagger

| Role | Email | Password |
|---|---|---|
| Admin | `demo@taskpulse.dev` | `Demo12345!` |
| Member | `member@taskpulse.dev` | `8d$wguK!cUTQ` |

Pre-seeded with a sample org ("Acme Studio"), 3 projects, and 18 tasks across every board column so there's something to look at right away. This is a shared public demo account — feel free to poke around, create/edit/drag tasks, etc., but don't rely on anything you put in it sticking around.

Hosted on Render's free tier, so the API spins down after 15 minutes idle — the first request after a break can take 30-50s to wake up.

## Stack

**Backend** — ASP.NET Core 8 Web API, Clean Architecture (Domain / Application / Infrastructure / Api), CQRS with MediatR, EF Core 8 + PostgreSQL (Npgsql), ASP.NET Identity, JWT access/refresh token auth, role-based authorization (Admin/Member), SignalR, xUnit + Moq + FluentAssertions.

**Frontend** — React 18, TypeScript, Vite, Redux Toolkit (session state), TanStack React Query (server state), React Router, Axios with automatic token refresh, `@microsoft/signalr`.

**Infra** — Docker Compose (PostgreSQL + API + web), GitHub Actions CI (build, test, Docker image build).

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

## Deploying (free) on Render

This repo includes a `render.yaml` Blueprint that provisions all three pieces on Render's free tier: a free PostgreSQL instance, a Docker web service for the API, and a static site for the frontend.

1. Push this repo to GitHub.
2. In the [Render dashboard](https://dashboard.render.com), click **New > Blueprint** and point it at the repo. Render reads `render.yaml` and creates `taskpulse-db`, `taskpulse-api`, and `taskpulse-web` automatically.
3. The API's `ConnectionStrings__DefaultConnection` and `Jwt__Secret` are wired up for you (`fromDatabase` / `generateValue`); migrations run automatically on first boot.
4. If Render assigns different URLs than `taskpulse-api.onrender.com` / `taskpulse-web.onrender.com` (names were taken — `onrender.com` subdomains are global, not per-account, so a service name can collide with a *different person's* unrelated app), update `Cors__AllowedOrigins__0` in `render.yaml` and `VITE_API_BASE_URL` to the real assigned URLs, then push. Render's Blueprint sync re-applies `render.yaml`'s env vars on the next deploy.

**"Getting a CORS error" after deploy almost always means this, not an actual CORS misconfiguration:** check the browser's network tab for which host the failing request actually went to. If it's not your real `taskpulse-api-*.onrender.com` URL, the frontend was built with a stale/wrong `VITE_API_BASE_URL` — since Vite bakes env vars in at build time, fix the value and trigger a rebuild (env var changes alone don't rebuild a static site).

Notes: the free web service spins down after 15 minutes idle, so the first request after a break takes 30-50s to cold-start; the free Postgres instance expires after 90 days unless upgraded.

## Running locally

### Option A — Docker Compose (simplest)

```bash
docker compose up --build
```

- API: http://localhost:5080/swagger
- Web: http://localhost:5173

### Option B — run backend and frontend directly

Requires the .NET 8 SDK, Node 20+, and a reachable PostgreSQL instance.

```bash
# 1. Start PostgreSQL (or point ConnectionStrings:DefaultConnection in appsettings.json at your own instance)
docker run -d --name taskpulse-pg -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=taskpulse -p 5432:5432 postgres:16-alpine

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
