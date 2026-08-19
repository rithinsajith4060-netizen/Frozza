# Frozza Matrix ERP

Modular monolith ERP foundation: **React + TypeScript** frontend and **ASP.NET Core** backend with Control DB multi-tenancy, RBAC JWT claims, workflow engine, and audit trail.

## Repo structure
```
backend/          ASP.NET Core modular monolith
frontend/         React + Vite + MUI
docs/             Architecture & Control DB notes
docker-compose.yml  SQL Server + Redis
```

## Quick start (local, in-memory platform DB)

### 1. API
```bash
cd backend/src/Frozza.Api
dotnet run
```
- OpenAPI: http://localhost:5080/openapi/v1.json
- Health: http://localhost:5080/health
- Dev token: `POST /api/auth/dev-token`

### 2. Web
```bash
cd frontend
npm install
npm run dev
```
Open http://localhost:5173 — sign in with `admin@frozza.local`.

### 3. Optional SQL Server
```bash
docker compose up -d
```
Then set `Platform:UseInMemory` to `false` in `appsettings.json`.

## Demo flow
1. Login (issues JWT with `tenantId` / `companyId` — not database name)
2. Dashboard → Finance invoices
3. Create invoice → workflow starts + audit write
4. Approve invoice → audit records status change
5. Any module route calls `/api/{module}/meta` to confirm scaffolding

## Seeded demo IDs
| Entity | Id |
|---|---|
| Tenant | `11111111-1111-1111-1111-111111111111` |
| Company | `22222222-2222-2222-2222-222222222222` |
| User | `33333333-3333-3333-3333-333333333333` |

## Tech stack
| Layer | Choice |
|---|---|
| Frontend | React, TypeScript, MUI, TanStack Query, Zustand |
| Backend | ASP.NET Core modular monolith |
| ORM | EF Core |
| Auth | JWT (dev) → OAuth2/OIDC (Entra ID) |
| Data | SQL Server / Azure SQL + hybrid tenant DBs |
| Cache / bus | Redis, Azure Service Bus (planned) |
