# Store Web API

A Web API for a simple online store (users, products, categories and orders), built with **ASP.NET Core on .NET 10**.
The client side is plain HTML/JavaScript, served as static files from the `WebApi/wwwroot` directory.

## Architecture

The API follows **REST** principles: resource-based routes, HTTP verbs by meaning and status codes that match the outcome.

The solution is split into layers, each in its own project. References only point downward:

```
WebApi  →  Services  →  Repository  →  Entities
   ↓
  DTOs
```

| Layer | Project | Responsibility |
|---|---|---|
| Application | `WebApi` | Controllers, static files (`wwwroot`), middleware, AutoMapper profile, configuration |
| Services | `Services` | Business logic |
| Repositories | `Repository` | Database access through Entity Framework Core (`storeDBContext`) |
| Entities | `Entities` | The classes that map to the database tables |
| DTOs | `DTOs` | Data transfer objects |

### DTOs

DTOs are implemented as C# `record` types. They:
- carry only the data each request or response needs,
- avoid circular references between related entities during serialization,
- hide properties that must not be exposed (such as a user's password).

Mapping between entities and DTOs is done with **AutoMapper**, in the controllers only.

### Dependency Injection

The layers communicate through interfaces (`I*Service`, `I*Repository`) injected through the constructor. All services and repositories are registered in `WebApi/Program.cs`.

### Asynchronous Code

The entire project uses `async`/`await` and `Task`, from the controllers down to the database calls. Threads are not blocked while waiting for the database, so the server can handle more requests at once.

## Database

- **SQL Server**, accessed through **Entity Framework Core** as the ORM.
- Both approaches are used:
  - **Database-First:** the `storeDBContext` and the entities were scaffolded from the existing database with EF Core Power Tools.
  - **Code-First:** schema changes are applied with EF Core migrations (`Repository/Migrations`).

```bash
dotnet ef migrations add <Name> --project Repository --startup-project WebApi
dotnet ef database update --project Repository --startup-project WebApi --environment Home
```

## Configuration

Settings are kept in `appsettings` files, one per environment:

| File | Used for |
|---|---|
| `appsettings.json` | Shared settings for all environments |
| `appsettings.Development.json` | Development |
| `appsettings.Home.json` | Home machine, including its connection string |
| `appsettings.School.json` | School machine, including its connection string |

## API Documentation

All endpoints are documented with **OpenAPI**:
- OpenAPI document: `/openapi/v1.json`
- Swagger UI: `/swagger`

Both are enabled in the `Development`, `Home` and `School` environments.

## Logging and Middleware

- **Logging:** the **NLog** library (`WebApi/nlog.config`). Info-level logs and above are written as JSON to `WebApi/LoggerMsg/logger-<date>.txt`, and errors are also sent by email.
- **Error handling middleware** (`ErrorHandlingMiddleware`): catches unhandled exceptions, logs them and returns status code 500.
- **Rating middleware** (`RatingMiddleware`): records every request to the API (`/api/...`) in the `Rating` table: host, method, path, referer, user agent and date.
- **HTTPS:** enforced with `UseHttpsRedirection`.

## Getting Started

```bash
dotnet build WebApi.slnx
dotnet run --project WebApi --no-launch-profile -e ASPNETCORE_ENVIRONMENT=Home
```

The API then runs at `http://localhost:5000`.

## Tests

The `WebApi.Tests` project (xUnit + Moq) has unit tests for the controllers, services and repositories, and integration tests for the repositories that run against a real SQL Server test database.

```bash
dotnet test WebApi.slnx                                     # all tests
dotnet test WebApi.Tests --filter "Category!=Integration"   # unit tests only, no database
```
