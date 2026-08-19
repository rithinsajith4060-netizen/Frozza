# Frozza Matrix ERP — Architecture

## Goals
Multi-company, multi-country, multi-currency, multi-language ERP with RBAC, SSO, audit trails, workflow, and hybrid tenant isolation.

## Style
**Modular monolith + Clean Architecture** for V1. Extract services later only when a module's scale justifies it.

```
React (TS) → ASP.NET Core API → Platform (Identity / Workflow / Audit)
                                      ↓
                                 CONTROL DB
                                      ↓
                         Tenant resolution (shared or dedicated DB)
```

## JWT claims (never put DatabaseName in the token)
```json
{
  "sub": "33333333-3333-3333-3333-333333333333",
  "tenantId": "11111111-1111-1111-1111-111111111111",
  "companyId": "22222222-2222-2222-2222-222222222222",
  "roles": ["FinanceManager"]
}
```

Backend resolves the connection string from Control DB + secret store.

## Database split
| Store | Purpose |
|---|---|
| Control DB | Tenants, companies, users, roles, permissions, mappings, feature flags |
| Tenant DB(s) | Business data (Finance, Inventory, Sales, …) |
| Audit DB | Compliance audit logs |

Hybrid tenancy:
- SME → shared tenant DB + `TenantId`
- Enterprise → dedicated DB via `DatabaseMappings`

## Backend layout
- `Frozza.BuildingBlocks` — entities, results, abstractions
- `Frozza.Platform` — Control DB, tenancy middleware, auth, audit, workflow
- `Frozza.Modules.*` — Domain / Application / Infrastructure / Api folders
- `Frozza.Api` — host composition root

## Frontend layout
Module folders under `frontend/src/modules/*` with shared services, auth store (Zustand), TanStack Query, MUI shell.

## Cross-cutting
- **WorkflowEngine** — approval matrix shared by Finance, Procurement, HRMS, …
- **AuditService** — every sensitive mutation writes AuditLog
- **ITenantContext** — filled by `TenantMiddleware` from JWT

## Next build slices
1. EF migrations for Control + Tenant schemas
2. Entra ID / OIDC (disable `Jwt:UseDevTokens`)
3. Persist workflow definitions
4. Deepen Finance → Procurement → Inventory loop
5. Power BI / reporting DB
