# Loan Management System

A lightweight loan management system for internal assets (laptops, tools, etc.) built on .NET 10 Web API with Clean Architecture and DDD principles, with a Blazor Server UI.

---

## Running the Solution

### Prerequisites
- .NET 10 SDK
- MS SQL Server Express or LocalDB (included with Visual Studio)

### Steps

```bash
# 1. Install dotnet-ef (if not already installed)
dotnet tool install --global dotnet-ef

# 2. Apply migrations (creates the CleanArchDb database)
dotnet ef database update --project src/Infrastructure --startup-project src/WebAPI

# 3. Start the API (terminal 1)
dotnet run --project src/WebAPI

# 4. Start the Blazor UI (terminal 2)
dotnet run --project src/BlazorUI
```

| Service   | URL |
|-----------|-----|
| Blazor UI | `http://localhost:5095` |
| WebAPI    | `http://localhost:5094` |
| Swagger   | `http://localhost:5094/swagger` |

> **Visual Studio:** Open `MTwoMResrvationSystem.slnx` — the solution is configured for multi-startup (WebAPI + BlazorUI). Press **F5** and both applications will start automatically, opening the browser on the Blazor UI.

### Connection String

Default connection string in `src/WebAPI/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=CleanArchDb;Trusted_Connection=True;"
}
```

For SQL Server Express change to:
```
Server=.\SQLEXPRESS;Database=CleanArchDb;Trusted_Connection=True;
```

---

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/assets` | List all assets with their current status |
| `POST` | `/api/assets` | Create a new asset |
| `POST` | `/api/loans/checkout` | Checkout an asset |
| `POST` | `/api/loans/{loanId}/return` | Return a borrowed asset |
| `GET` | `/api/loans/active` | List active loans (including overdue) |
| `POST` | `/api/reservations` | Create a reservation |
| `DELETE` | `/api/reservations/{id}` | Cancel a reservation |

### Examples

**Create an asset:**
```json
POST /api/assets
{ "name": "MacBook Pro 14", "serialNumber": "SN-001", "description": "M3 Pro, 18GB RAM" }
```

**Checkout:**
```json
POST /api/loans/checkout
{ "assetId": 1, "borrowedBy": "john.doe@company.com", "dueDate": "2026-05-01T00:00:00Z" }
```

**Return:**
```
POST /api/loans/1/return
```

**Reserve:**
```json
POST /api/reservations
{ "assetId": 1, "reservedBy": "jane.smith@company.com", "reservedFrom": "2026-05-10T08:00:00Z", "reservedUntil": "2026-05-15T18:00:00Z" }
```

---

## Architecture

### Layer Structure (Clean Architecture)

```
src/
├── Domain/          # Domain core — no external dependencies
├── Application/     # Use cases — depends only on Domain
├── Infrastructure/  # EF Core, repositories — depends on Application
├── WebAPI/          # HTTP layer — depends on Application + Infrastructure
└── BlazorUI/        # Blazor Server UI — calls WebAPI via HttpClient
```

### Domain (DDD)

Three entities with encapsulated business rules:

- **`Asset`** — aggregate with methods `Checkout()`, `Return()`, `Reserve()`, `CancelReservation()`. Each method validates the current state and throws `BusinessRuleException` on rule violations (e.g. attempting to check out an asset that is not `Available`).
- **`Loan`** — loan record with `MarkAsReturned()` method. Contains: who borrowed it, when, due date, status (Active/Returned).
- **`Reservation`** — reservation with `Cancel()` method. Status: Active/Cancelled.

Entities are constructed via factory methods (`Asset.Create(...)`) — the direct constructor is private (used only by EF Core).

### Application (CQRS via MediatR)

- Each use case is a standalone `IRequest` handler
- FluentValidation validates input via a MediatR pipeline behaviour before each handler
- Repository interfaces (`IAssetRepository`, `ILoanRepository`, `IReservationRepository`) are defined here — Application has no dependency on EF Core

### Infrastructure (Repository Pattern)

- `ApplicationDbContext` — EF Core DbContext with entity configurations
- Each repository implements the interface from Application and uses `ApplicationDbContext` internally
- Since DbContext is registered as `Scoped`, all repositories within a single request share one transaction

### Error Handling

`ExceptionHandlingMiddleware` maps domain exceptions to HTTP status codes:
- `NotFoundException` → 404 Not Found
- `BusinessRuleException` → 409 Conflict
- `ValidationException` → 422 Unprocessable Entity
