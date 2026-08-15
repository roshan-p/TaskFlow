# TaskFlow

TaskFlow is a .NET 8 sample application that demonstrates **Clean Architecture** with CQRS, domain-driven design, and integration testing.

## Architecture

```
TaskFlow.Api              → HTTP endpoints, middleware, composition root
TaskFlow.Application      → CQRS handlers, validation, Result<T> pattern
TaskFlow.Domain           → Entities, value objects, domain rules
TaskFlow.Infrastructure   → EF Core, SQLite persistence, seed data
```

### Patterns

- **CQRS with MediatR** — commands and queries with dedicated handlers
- **FluentValidation** — request validation via `ValidationBehavior` pipeline
- **Result pattern** — handlers return `Result` / `Result<T>` instead of throwing for expected failures
- **Rich domain model** — `WorkItem` enforces valid status transitions and invariants
- **Value objects** — `EmailAddress` encapsulates email validation

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Run locally

```bash
cd /Users/ropandey/Documents/GitHub/TaskFlow
dotnet restore
dotnet build
dotnet run --project src/TaskFlow.Api
```

API: `http://localhost:5xxx` (see launchSettings)  
Swagger UI: `/swagger` (Development)  
Health check: `/health`

On startup the app applies EF migrations and seeds:

- 1 team (`Engineering`)
- 1 project (`TaskFlow MVP`)
- 2 work items

## API examples

### List teams

```http
GET /api/teams
```

### Create a team

```http
POST /api/teams
Content-Type: application/json

{ "name": "Platform" }
```

### Create a project

```http
POST /api/teams/{teamId}/projects
Content-Type: application/json

{ "name": "Mobile App", "description": "Customer mobile experience" }
```

### Create a work item

```http
POST /api/workitems
Content-Type: application/json

{
  "projectId": "{projectId}",
  "title": "Implement login",
  "description": "OAuth2 login flow",
  "priority": "High",
  "assigneeEmail": "dev@example.com",
  "dueDate": "2026-05-01"
}
```

### Change work item status

```http
PATCH /api/workitems/{id}/status
Content-Type: application/json

{ "status": "InProgress" }
```

Valid transitions are enforced in the domain (e.g. `Done` cannot move directly to `Todo`; use `Cancelled` first).

### List work items for a project

```http
GET /api/workitems?projectId={projectId}&status=Todo
```

## Tests

```bash
dotnet test
```

- **TaskFlow.Domain.Tests** — status transitions, `EmailAddress` validation
- **TaskFlow.Application.Tests** — handler tests with mocked `ITaskFlowDbContext`
- **TaskFlow.Api.IntegrationTests** — full HTTP flow via `WebApplicationFactory`

## Docker

```bash
docker compose up --build
```

The API is exposed on port `8080`.

## Configuration

`src/TaskFlow.Api/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=taskflow.db"
}
```

SQLite database file is created in the API working directory.
