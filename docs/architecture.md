# Architecture

```mermaid
flowchart TB
  Client[Web / Mobile Client] --> API[ASP.NET Core API]
  API --> Auth[Identity + JWT]
  API --> Tenant[TenantContext: company_id claim]
  API --> App[Application Services]
  App --> Domain[Domain Rules]
  App --> Infra[Infrastructure / EF Core]
  Tenant --> Infra
  Infra --> Filters[Global tenant query filters]
  Infra --> SQL[(SQL Server)]
  SQL --> Ledger[Stock movement ledger]
```

The solution is a modular monolith. HTTP concerns live in the API, request contracts and tenant abstractions live in Application, business records and stock invariants live in Domain, and SQL Server / Identity implementations live in Infrastructure. No cross-tenant tenant ID is accepted from CRUD payloads.
