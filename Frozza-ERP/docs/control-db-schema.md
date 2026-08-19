# Control DB schema

## Tables
- **Tenants** — TenantId, TenantCode, TenantName, Status, IsolationMode, DatabaseServer, DatabaseName, ConnectionSecretName, CreatedDate
- **Companies** — CompanyId, TenantId, CompanyCode, CompanyName, CountryId, CurrencyId, Timezone, Status
- **Users** — UserId, TenantId, Email, Name, IdentityProviderId, Status
- **Roles** — RoleId, TenantId, RoleName
- **Permissions** — PermissionId, Module, Resource, Action (e.g. `Finance | Invoice | Approve`)
- **RolePermissions** / **UserRoles** — RBAC join tables
- **DatabaseMappings** — TenantId → Shared|Dedicated + secret reference
- **Countries / Currencies / Languages**
- **FeatureFlags / Subscriptions / SystemConfigurations**

## Permission examples
```
Finance.Invoice.Create
Finance.Invoice.Approve
Finance.Invoice.Delete
Inventory.Stock.View
Inventory.Stock.Adjust
HRMS.Employee.Create
HRMS.Employee.View
```

## Security note
Store `ConnectionSecretName` (Key Vault reference), not raw SQL passwords, in Control DB.
