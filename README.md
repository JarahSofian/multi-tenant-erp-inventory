# Multi-Tenant ERP & Inventory Management

A modular-monolith ERP backend for small and medium-sized businesses, built with ASP.NET Core Web API, EF Core, SQL Server, Identity and JWT. Each company is a tenant with isolated products, partners, warehouses, orders and inventory history.

> Portfolio / learning project. This initial release demonstrates tenant-scoped data access and transactional stock workflows. It is not yet production-certified; see Known limitations.

## Technology
- .NET 10 / ASP.NET Core 10
- Entity Framework Core 10 + SQL Server
- ASP.NET Core Identity + JWT
- xUnit
- Docker Compose

## Features
- Company registration and Admin account provisioning
- JWT authentication and Admin/Manager/Employee role foundation
- Tenant-owned categories, products, suppliers, customers and warehouses
- Purchase and sales order creation
- Purchase receiving and sales fulfillment
- Multi-warehouse stock transfers
- Append-only inventory movement records
- Low-stock endpoint and paginated product / movement queries
- Centralized problem responses and validation checks
- Unique tenant-scoped SKU, warehouse code and stock-balance indexes

## Tenant isolation design
1. Company registration creates a Company and an Identity user whose `CompanyId` is assigned by the server.
2. Login issues a signed JWT containing a server-derived `company_id` claim. The API never accepts a tenant identifier from ordinary CRUD request bodies.
3. `TenantContext` reads the claim from the authenticated principal.
4. EF Core global query filters scope every tenant-owned entity to `TenantContext.CompanyId`.
5. `SaveChanges` stamps the current tenant on new entities and rejects modified records whose tenant differs.
6. Related entity IDs are resolved through filtered DbSets, so changing a product, warehouse, order or customer ID cannot cross the tenant boundary.

## Inventory consistency
- Receive, fulfill and transfer operations run inside SQL Server `SERIALIZABLE` transactions.
- Sales and transfers reject insufficient stock; negative balances are not allowed by domain rules.
- Each stock adjustment writes a StockMovement record with operation, reference, actor, delta and resulting balance in the same transaction.
- StockBalance uses SQL Server `rowversion` as an additional optimistic concurrency token.
- A unique index protects one balance row per company / warehouse / product.
- If any line fails, the transaction is disposed without commit and all changes roll back.

## Run locally with Docker
1. Install Docker Desktop with WSL 2 enabled.
2. Copy `.env.example` to `.env`.
3. Replace both sample values with strong local-only secrets. Never commit `.env`.
4. Run `docker compose up --build`.
5. Check `http://localhost:8080/health`.
6. Open `http://localhost:8080/openapi/v1.json` for the development OpenAPI document.

Development startup uses `EnsureCreated` to create the initial database schema. For production, replace this with committed EF Core migrations and a controlled migration deployment step; `EnsureCreated` and migrations should not be mixed on the same database.

## First API workflow
1. `POST /api/account/register-company` with `{ "companyName": "Northwind Demo", "email": "admin@example.test", "password": "ChangeThis_12345!" }`.
2. `POST /api/account/login` with the same email/password; copy `accessToken`.
3. Send `Authorization: Bearer <token>` on protected endpoints.
4. Create a category, product and warehouse.
5. Create a supplier/customer and purchase/sales order.
6. Receive a purchase order using `POST /api/purchases/{id}/receive`.
7. Fulfill a sales order using `POST /api/sales/{id}/fulfill`.
8. Transfer stock using `POST /api/inventory/transfers`.
9. Inspect `/api/inventory/movements` and `/api/inventory/low-stock`.

## Build and tests
```bash
dotnet restore MultiTenantErp.slnx
dotnet build MultiTenantErp.slnx --configuration Release
dotnet test MultiTenantErp.slnx --configuration Release
```
The included xUnit suite tests stock arithmetic and transfer invariants. SQL Server integration tests for tenant escape attempts, concurrent fulfillment and transaction rollback are required before production use.

## Repository structure
```text
src/Erp.Api             HTTP endpoints, middleware, composition root
src/Erp.Application     DTOs, tenant abstraction, inventory rules
src/Erp.Domain          Tenant entities and business records
src/Erp.Infrastructure  EF Core, Identity, tenant context, inventory transactions
tests/Erp.UnitTests     Domain/application unit tests
docs                    Architecture and ERD
postman                 API collection
```

## Known limitations / next engineering steps
- Add committed EF Core migrations; the current Development path uses `EnsureCreated`.
- Add SQL Server-backed integration tests for tenant isolation, concurrent stock updates, rollback and cross-tenant ID substitution.
- Add explicit order approval / cancellation workflows, full order-line read endpoints, and report exports.
- Add audit events for master-data changes, rate limiting, email verification, password reset and refresh-token rotation.
- Apply role policies per endpoint; the initial endpoints currently require authentication, while role assignment is established during registration.
- Add retry handling for SQL deadlocks / serialization failures and idempotency keys for payment or external integrations.
- Validate company slug collisions beyond the normalized company name and add tenant administration / invitations.

## License
No license is granted in this portfolio snapshot. Add a license only after choosing terms deliberately.
