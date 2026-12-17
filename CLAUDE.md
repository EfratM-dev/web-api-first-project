# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

ASP.NET Core Web API (.NET 10) for a simple store: users, products, categories and orders, backed by SQL Server through EF Core. A small static front end (plain HTML/JS) is served from `WebApi/wwwroot`.

## Commands

```bash
dotnet build WebApi.slnx                                   # build the whole solution
dotnet run --project WebApi                                # run (launch profile "http" → http://localhost:5245, env Development)
dotnet run --project WebApi --no-launch-profile -e ASPNETCORE_ENVIRONMENT=Home     # run against the Home DB (http://localhost:5000)
dotnet run --project WebApi --no-launch-profile -e ASPNETCORE_ENVIRONMENT=School   # run against the School DB (http://localhost:5000)
dotnet test WebApi.slnx                                    # run all tests
dotnet test WebApi.Tests --filter "FullyQualifiedName~UsersControllerTests"                   # one test class
dotnet test WebApi.Tests --filter "FullyQualifiedName~UsersControllerTests.Post_WeakPassword" # one test
dotnet test WebApi.Tests --filter "Category!=Integration"                                     # unit tests only, no database
dotnet test WebApi.Tests --filter "Category=Integration"                                      # integration tests only
```

Tests live in the `WebApi.Tests` project: unit tests for every layer (repositories, services, controllers) and integration tests for the repositories. Unit tests use Moq mocks and need no database. Integration tests run against a real SQL Server test database, and each test's data is rolled back. Every function has both a happy-path and an unhappy-path test.

Swagger UI is at `/swagger` and the OpenAPI doc at `/openapi/v1.json`, enabled only in the `Development`, `Home` and `School` environments. `WebApi/WebApi.http` holds sample requests.

EF Core migrations: the `DbContext` lives in `Repository`, but configuration comes from `WebApi`, so always pass both:

```bash
dotnet ef migrations add <Name> --project Repository --startup-project WebApi
dotnet ef database update --project Repository --startup-project WebApi --environment Home
```

## Configuration

- The connection string `myConnectionString` is **only** in `appsettings.Home.json` and `appsettings.School.json` (per-machine SQL Server). (the "IIS Express" profile uses `Home`).
- Logging is NLog (`WebApi/nlog.config`): Info+ goes as JSON to `WebApi/LoggerMsg/logger-<date>.txt`; Error+ is also emailed via SMTP.

## Architecture

Layered solution; each layer is its own project, with references only pointing downward:

`WebApi` (controllers, AutoMapper profile) → `Services` → `Repository` (EF Core `storeDBContext`) → `Entities`
`DTOs` is referenced only by `WebApi`.

- **DTOs ↔ Entities mapping happens only in controllers.** Services and repositories work purely with `Entities` types. All maps are in `WebApi/Mapper.cs`; when adding a DTO, add its map there. DTOs are C# `record`s with positional constructors, so computed/flattened fields (e.g. `ProductDTO.CategoryName`, `ToOrderItemDTO.ProductName`/`Price`) use `ForCtorParam`, not `ForMember`.
- DTO naming convention: `From*DTO` = request body, `To*DTO` = response, `LoginUserDTO` for login.
- Every service and repository has an `I*` interface and is registered as **Transient** in `WebApi/Program.cs`; the `DbContext` is registered Transient too. New services/repositories must be registered there.
- `storeDBContext` and the entity classes in `Entities` were scaffolded database-first with EF Core Power Tools (`efpt.config.json`, fluent API only, `DateOnly` enabled). keep that mapping in sync if regenerating or editing entities.
- Business rules live in services (e.g. `UsersService` throws on duplicate email; controllers catch and return `BadRequest(ex.Message)`).
- Product search (`ProductsRepository.Get`) builds a single EF query from optional filters (name, description, min/max price, `categoryIds` from the query string), ordered by price.

## Design Principles

- **REST API:** the API follows REST principles: resource-based plural routes, HTTP verbs by meaning, matching status codes, DTOs as request/response bodies. See `.claude/rules/rest-api.md`.
- **Dependency injection:** every dependency is injected through the constructor as an interface (`I*Service`, `I*Repository`, `IMapper`, `ILogger<T>`, `IConfiguration`) and registered in `WebApi/Program.cs`; classes never `new` up their dependencies.
- **`async`/`await` and `Task`:** all I/O (database access through EF Core) is asynchronous from repository to controller: methods return `Task<T>` / `Task`, use EF Core's async methods (`ToListAsync`, `FindAsync`, `SaveChangesAsync`…) and are awaited all the way up, never blocked with `.Result` or `.Wait()`.
