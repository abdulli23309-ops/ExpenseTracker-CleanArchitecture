<div align="center">

# 💰 Expense Tracker API

**A production-style personal finance REST API built with ASP.NET Core 10 and Clean Architecture.**

[![.NET](https://img.shields.io/badge/.NET-10-512BD4?style=flat-square&logo=dotnet&logoColor=white)](#)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-10-512BD4?style=flat-square&logo=dotnet&logoColor=white)](#)
[![C%23](https://img.shields.io/badge/C%23-12-239120?style=flat-square&logo=csharp&logoColor=white)](#)
[![SQL Server](https://img.shields.io/badge/SQL%20Server-LocalDB-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white)](#)
[![EF Core](https://img.shields.io/badge/EF%20Core-10-512BD4?style=flat-square)](#)
[![Dapper](https://img.shields.io/badge/Dapper-2.1-A91D22?style=flat-square)](#)
[![Clean Architecture](https://img.shields.io/badge/Architecture-Clean-1E90FF?style=flat-square)](#)
[![FluentValidation](https://img.shields.io/badge/FluentValidation-12-6DB33F?style=flat-square)](#)
[![Swagger](https://img.shields.io/badge/API%20Docs-Swagger-85EA2D?style=flat-square&logo=swagger&logoColor=black)](#)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg?style=flat-square)](#-license)

</div>

---

## Overview

Expense Tracker API is a REST backend for personal finance management — expenses, categories, monthly budgets, and spending reports — built to demonstrate how a real ASP.NET Core service should be layered, validated, and made maintainable, rather than as a single-file CRUD demo.

The core problem it solves: give a user a place to log expenses against categories, set a monthly budget per category, and get back meaningful answers — *"how much have I spent this month?"*, *"which category is over budget?"*, *"where is most of my money going?"* — without hand-rolling SQL in the client.

Architecturally, the project is a deliberate exercise in **Clean Architecture**: the domain model owns its own invariants, business rules live in an application layer that knows nothing about HTTP or SQL, and every outward-facing concern (EF Core, Dapper, Swagger, exception handling) is pushed to the edges.

---

## Features

- 🧾 **Expense Management** — full CRUD, scoped per user
- 🗂️ **Category Management** — full CRUD, scoped per user
- 📊 **Budget Management** — full CRUD with duplicate-budget prevention (one budget per category, per month, per user)
- 📈 **Monthly Summary Report** — totals and expense counts grouped by month
- 📉 **Monthly Expenses Report** — spending trend across a given year
- 🥧 **Expenses by Category Report** — aggregate spend per category
- 🏆 **Top Spending Categories Report** — ranked highest-spend categories
- 🎯 **Budget Utilization Report** — budget vs. actual spend, with utilization %
- 🏠 **Dashboard Summary** — current-month totals at a glance
- 🕒 **Recent Expenses Feed** — latest transactions across all categories
- ✅ **Two-layer Validation** — FluentValidation at the API boundary + domain invariants inside entities
- 🛡️ **Global Exception Handling** — unhandled exceptions mapped to RFC 7807 `ProblemDetails` responses
- ❤️ **Health Check Endpoint** — `/health` for liveness monitoring
- 📘 **Swagger / OpenAPI Documentation** — interactive API explorer in Development
- 🗑️ **Soft Delete** — enforced globally via EF Core query filters, no hard deletes
- 🌱 **Automatic Demo Data Seeding** — a demo user is seeded on first run so the API is usable immediately

> Only capabilities that exist in the codebase today are listed above. Authentication is intentionally **not** listed as a feature — see [Getting Started](#-getting-started) and [Future Improvements](#-future-improvements) for why.

---

## Architecture

The solution follows the classic **Clean Architecture** (Onion Architecture) dependency rule: dependencies point inward, and the Domain layer has zero knowledge of anything outside itself. This is enforced at the project-reference level, not just by convention — `Domain.csproj` has no project references at all.

```mermaid
graph TD
    subgraph Presentation["🎯 ExpenseTracker.API"]
        A1[Controllers]
        A2[GlobalExceptionMiddleware]
        A3[Swagger / Program.cs — Composition Root]
    end
    subgraph AppLayer["⚙️ ExpenseTracker.Application"]
        B1[Services — business rules]
        B2[DTOs]
        B3[FluentValidation Validators]
        B4[Static Mappers]
        B5[Repository / Service Interfaces]
    end
    subgraph DomainLayer["🧩 ExpenseTracker.Domain"]
        C1[Entities — User, Category, Expense, Budget]
        C2[BaseEntity — audit + soft delete]
        C3[DomainException]
    end
    subgraph InfraLayer["🗄️ ExpenseTracker.Infrastructure"]
        D1[EF Core Repositories]
        D2[Dapper ReportRepository]
        D3[ApplicationDbContext + Configurations]
        D4[Migrations + DatabaseSeeder]
    end

    Presentation --> AppLayer
    Presentation --> InfraLayer
    AppLayer --> DomainLayer
    InfraLayer --> AppLayer
    InfraLayer --> DomainLayer
```

**Layer responsibilities:**

| Layer | Responsibility |
|---|---|
| **Domain** | Entities, invariants, domain exceptions. No framework dependencies whatsoever. |
| **Application** | Use-case orchestration (Services), DTOs, validation rules, entity↔DTO mapping, and the abstractions (`IXRepository`, `IXService`) that the outer layers implement/consume. |
| **Infrastructure** | EF Core `DbContext`, entity configurations, migrations, seeding, and repository implementations — including a Dapper-based repository for reporting. |
| **API (Presentation)** | Controllers, middleware, Swagger, and the composition root (`Program.cs`) that wires everything together via DI. |

Dependency Inversion is visible in practice: `Application` defines `IExpenseRepository`, and `Infrastructure` implements it — the inner layer never references the outer one.

---

## Project Structure

```
ExpenseTracker/
├── ExpenseTracker.slnx
└── src/
    ├── ExpenseTracker.API/                 # Presentation layer
    │   ├── Controllers/                    # CategoryController, ExpenseController,
    │   │                                    # BudgetController, ReportsController
    │   ├── Extensions/                      # SwaggerExtensions
    │   ├── Middleware/                      # GlobalExceptionMiddleware
    │   ├── Program.cs                       # Composition root & pipeline
    │   └── appsettings.json
    │
    ├── ExpenseTracker.Application/          # Application layer (use cases)
    │   ├── DTOs/                            # Request/response contracts
    │   ├── Interfaces/                      # Repository & service abstractions
    │   ├── Mappings/                        # Static entity ↔ DTO mappers
    │   ├── Services/                        # CategoryService, ExpenseService, BudgetService
    │   ├── Validators/                      # FluentValidation rules
    │   └── DependencyInjection.cs
    │
    ├── ExpenseTracker.Domain/               # Domain layer (enterprise rules)
    │   ├── Base/                            # BaseEntity (Id, audit fields, soft delete)
    │   ├── Entities/                        # User, Category, Expense, Budget
    │   ├── Enums/                           # ExpenseStatus
    │   └── Exceptions/                      # DomainException
    │
    └── ExpenseTracker.Infrastructure/       # Infrastructure layer
        ├── Data/
        │   ├── Configurations/              # EF Core Fluent API configs
        │   ├── ApplicationDbContext.cs
        │   └── DatabaseSeeder.cs
        ├── Migrations/                      # EF Core migrations
        ├── Repositories/                    # EF Core repos + Dapper ReportRepository
        └── DependencyInjection.cs
```

<details>
<summary><strong>What each project is responsible for</strong></summary>

- **`ExpenseTracker.API`** — the only project that knows about HTTP. Hosts controllers, the exception-handling middleware, Swagger configuration, health checks, and the `Program.cs` composition root.
- **`ExpenseTracker.Application`** — the "use case" layer. Contains service interfaces and implementations that orchestrate repositories and mappers to fulfill a request, plus all DTOs and FluentValidation rules.
- **`ExpenseTracker.Domain`** — the innermost layer. Entities enforce their own invariants in their constructors and mutation methods, throwing `DomainException` when violated. No EF Core, no ASP.NET Core — pure C#.
- **`ExpenseTracker.Infrastructure`** — implements the interfaces defined by `Application`. Houses the EF Core `DbContext`, entity type configurations, migrations, database seeding, and both repository styles (EF Core for transactional CRUD, Dapper for reporting).

</details>

---

## Technologies Used

| Category | Technology |
|---|---|
| Framework | .NET 10 / ASP.NET Core 10 |
| Language | C# |
| ORM (writes) | Entity Framework Core 10 |
| Micro-ORM (reporting) | Dapper |
| Database | SQL Server (LocalDB by default) |
| Validation | FluentValidation |
| API Documentation | Swashbuckle (Swagger / OpenAPI) |
| Data Access | Repository Pattern + Generic Repository |
| Dependency Injection | Built-in ASP.NET Core DI container |
| Query Approach | LINQ (EF Core) + parameterized raw SQL (Dapper) |
| API Style | REST |
| Architecture | Clean Architecture (4-layer) |

---

## Request Flow

Two distinct flows exist in this codebase, and they're worth telling apart.

**Standard CRUD (Category / Expense / Budget):**

```
Controller → ICurrentUserService (resolve user) → Service (business rules)
          → Mapper (DTO ↔ Entity) → Repository (EF Core) → ApplicationDbContext
          → SQL Server → DTO → Response
```

**Reporting (`ReportsController`):**

```
Controller → ICurrentUserService → IReportRepository (Dapper, raw SQL)
          → SQL Server → DTO (materialized directly by Dapper) → Response
```

The reporting flow deliberately **skips the service layer** — `ReportsController` injects `IReportRepository` directly, since reports are read-only projections with no business rules to enforce. This keeps the CRUD services focused on things that actually need orchestration (ownership checks, duplicate-budget checks, mapping) while reports stay a thin, fast pass-through to hand-tuned SQL.

---

## Database

```mermaid
erDiagram
    USER ||--o{ CATEGORY : owns
    USER ||--o{ EXPENSE : owns
    USER ||--o{ BUDGET : owns
    CATEGORY ||--o{ EXPENSE : classifies
    CATEGORY ||--o{ BUDGET : "budgeted for"
```

**Entities:** `User`, `Category`, `Expense`, `Budget` — all inherit from `BaseEntity`, which provides `Id` (GUID), `CreatedAt`, `UpdatedAt`, `IsDeleted`, and `DeletedAt`.

**Soft delete** is implemented consistently: `BaseEntity.MarkAsDeleted()` flips `IsDeleted` and stamps `DeletedAt`, and `ApplicationDbContext` applies a **global query filter** (`HasQueryFilter`) on all four entities so soft-deleted rows are automatically excluded from every EF Core LINQ query. Because the reporting repository uses Dapper (which bypasses EF's query filters), each report query explicitly adds `WHERE IsDeleted = 0` to preserve the same guarantee.

**Relationships:** every `Category`, `Expense`, and `Budget` belongs to exactly one `User`; every `Expense` and `Budget` belongs to exactly one `Category`. All foreign keys use `DeleteBehavior.Restrict` — deletion is handled at the application level via soft delete, not cascading SQL deletes.

**EF Core Configurations:** each entity has a dedicated `IEntityTypeConfiguration<T>` class (`Fluent API`, not attributes) defining max lengths, `decimal(18,2)` precision for monetary fields, and a unique index on `User.Email`.

**Migrations:** a single `InitialCreate` migration creates all four tables with their foreign keys and indexes.

---

## Validation Strategy

Validation is layered twice, deliberately:

1. **FluentValidation (API boundary)** — every `Create*Dto` and `Update*Dto` has a corresponding validator (e.g. `CreateExpenseDtoValidator`), registered via `AddValidatorsFromAssemblyContaining<>()` and wired up with `AddFluentValidationAutoValidation()`. Invalid requests are rejected automatically before a controller action ever runs, returning a structured `400` response.
2. **Domain invariants (entity layer)** — entity constructors and mutation methods (`Expense(...)`, `UpdateDetails(...)`, etc.) independently re-validate their own rules and throw `DomainException` on violation. This means an entity can never exist in an invalid state, regardless of which code path constructs it — not just the API.

`AddProblemDetails()` is also registered, so framework-level errors (like model binding failures) come back in the same standardized shape as the custom exception handling described below.

---

## Error Handling

A custom `GlobalExceptionMiddleware` wraps the entire request pipeline and converts unhandled exceptions into RFC 7807-style `ProblemDetails` JSON (`application/problem+json`), logging every exception via `ILogger` before responding.

| Exception Type | HTTP Status |
|---|---|
| `ArgumentException` | 400 Bad Request |
| `UnauthorizedAccessException` | 401 Unauthorized |
| `InvalidOperationException` | 409 Conflict *(e.g. duplicate budget for a category/month)* |
| `KeyNotFoundException` | 404 Not Found |
| Anything else | 500 Internal Server Error |

Business rule violations that need a repository lookup — like "this category doesn't belong to you" or "a budget already exists for this category this month" — are raised as `InvalidOperationException` from the service layer and land on `409 Conflict`, which is a clean fit for those cases.

---

## Reporting Module

`ReportsController` exposes seven read-only endpoints, all backed by `ReportRepository`, which uses **Dapper with hand-written, parameterized SQL** rather than EF Core LINQ. This is a deliberate split from the transactional repositories: aggregation-heavy queries (`SUM`, `GROUP BY`, multi-table joins) are easier to reason about and tune as SQL than as LINQ, and Dapper maps result rows straight into report DTOs with no intermediate mapping step.

| Report | What it returns |
|---|---|
| Monthly Summary | Total spend and expense count, grouped by month, for a given year |
| Monthly Expenses | Spend trend across a given year |
| Expenses by Category | Total spend and count per category |
| Top Spending Categories | Highest-spend categories, ranked, with a configurable limit |
| Budget Utilization | Budget vs. actual spend, with utilization % per category |
| Dashboard Summary | Current-month totals: spend, expense count, budget, category count |
| Recent Expenses | Latest transactions across all categories |

---

## Dependency Injection

Composition happens through three focused extension methods, keeping `Program.cs` a thin orchestrator:

- **`AddApplication()`** *(Application layer)* registers `ICurrentUserService`, `ICategoryService`, `IExpenseService`, and `IBudgetService` — all **Scoped**.
- **`AddInfrastructure()`** *(Infrastructure layer)* registers `ApplicationDbContext` (via `AddDbContext`, Scoped by default) and every repository — `IUserRepository`, `ICategoryRepository`, `IExpenseRepository`, `IBudgetRepository`, `IReportRepository` — also Scoped.
- **`Program.cs`** *(API layer)* registers cross-cutting framework services directly: controllers, FluentValidation, Swagger, `ProblemDetails`, health checks, and CORS.

Everything is **Scoped**, which is the correct lifetime here — it matches the `DbContext`'s own lifetime and avoids sharing state across concurrent requests.

---

## API Endpoints

### Category

| Method | Route | Description |
|---|---|---|
| GET | `/api/Category` | Get all categories for the current user |
| GET | `/api/Category/{id}` | Get a category by ID |
| POST | `/api/Category` | Create a category |
| PUT | `/api/Category/{id}` | Update a category |
| DELETE | `/api/Category/{id}` | Soft-delete a category |

### Expense

| Method | Route | Description |
|---|---|---|
| GET | `/api/Expense` | Get all expenses for the current user |
| GET | `/api/Expense/{id}` | Get an expense by ID |
| POST | `/api/Expense` | Create an expense |
| PUT | `/api/Expense/{id}` | Update an expense |
| DELETE | `/api/Expense/{id}` | Soft-delete an expense |

### Budget

| Method | Route | Description |
|---|---|---|
| GET | `/api/Budget` | Get all budgets for the current user |
| GET | `/api/Budget/{id}` | Get a budget by ID |
| POST | `/api/Budget` | Create a budget (rejects duplicates for the same category/month) |
| PUT | `/api/Budget/{id}` | Update a budget amount |
| DELETE | `/api/Budget/{id}` | Soft-delete a budget |

### Reports

| Method | Route | Description |
|---|---|---|
| GET | `/api/Reports/monthly-summary/{year}` | Monthly totals for a given year |
| GET | `/api/Reports/monthly-expenses/{year}` | Monthly spend trend for a given year |
| GET | `/api/Reports/expenses-by-category` | Aggregate spend per category |
| GET | `/api/Reports/top-spending-categories?top=5` | Top N categories by spend |
| GET | `/api/Reports/budget-utilization/{year}/{month}` | Budget vs. actual spend |
| GET | `/api/Reports/dashboard-summary` | Current-month dashboard totals |
| GET | `/api/Reports/recent-expenses?count=10` | Most recent expenses |

### System

| Method | Route | Description |
|---|---|---|
| GET | `/health` | Liveness/health check endpoint |

---

## Getting Started

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB, Express, or full) — or update the connection string to point elsewhere
- An IDE: Visual Studio 2022+, JetBrains Rider, or VS Code

### Clone

```bash
git clone <your-repository-url>
cd ExpenseTracker
```

### Restore

```bash
dotnet restore
```

### Database

The default connection string in `appsettings.json` targets LocalDB:

```json
"DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=ExpenseTrackerDb;Trusted_Connection=True;MultipleActiveResultSets=true"
```

Update it if you're using a different SQL Server instance.

### Migrations

```bash
dotnet ef database update --project src/ExpenseTracker.Infrastructure --startup-project src/ExpenseTracker.API
```

### Run

```bash
dotnet run --project src/ExpenseTracker.API
```

On first run, `DatabaseSeeder` automatically inserts a demo user if the `Users` table is empty — **no manual seeding step required.**

### Swagger

With the app running in Development, open:

```
https://localhost:7271/swagger
```

> **Note on auth:** there is currently no login step. `ICurrentUserService` returns a fixed demo user ID for every request (matching the seeded demo user), so every endpoint is usable immediately out of the box — this is called out explicitly under [Future Improvements](#-future-improvements) rather than left implicit.

---

## Sample Screenshots

> _Add screenshots here to complete the picture for reviewers._

- 📸 Swagger UI — `docs/screenshots/swagger-ui.png`
- 📸 Folder Structure — `docs/screenshots/folder-structure.png`
- 📸 Database Diagram — `docs/screenshots/database-diagram.png`

---

## Future Improvements

- 🔐 JWT Authentication (replacing the current fixed demo-user `ICurrentUserService`)
- 🔁 Refresh Tokens
- 🐳 Docker & Docker Compose
- ⚡ Redis Caching for report queries
- 🧪 Unit Tests
- 🔗 Integration Tests
- 🚀 CI/CD Pipeline
- 📝 Structured Logging (e.g. Serilog)
- 👥 Role-Based Authorization

---

## Learning Outcomes

This project demonstrates practical, working implementation of:

- **Clean Architecture** with correctly enforced dependency direction across four projects
- **SOLID principles**, particularly Dependency Inversion via repository interfaces owned by the Application layer
- **Repository Pattern** with a shared generic base and entity-specific extensions
- **Dependency Injection** via composable `AddXxx()` extension methods
- **FluentValidation** combined with **domain-level invariant enforcement** for defense-in-depth validation
- **EF Core** — Fluent API configurations, global query filters, code-first migrations
- **Dapper** for hand-tuned, read-optimized reporting queries alongside an EF Core write path
- **REST API design** with consistent resource-based routing
- **Middleware** for centralized, standardized exception handling (`ProblemDetails`)

---

## License

This project does not yet include a `LICENSE` file. The badge and section above are placeholders — add a `LICENSE` file (MIT recommended) to the repository root to formally apply it:

```
MIT License

Copyright (c) <year> <your name>

Permission is hereby granted, free of charge, to any person obtaining a copy...
```
