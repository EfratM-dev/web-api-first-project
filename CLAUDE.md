# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Overview

ASP.NET Core Web API (.NET 10) for a simple store: users, products, categories and orders, backed by SQL Server through EF Core. A small static front end (plain HTML/JS) is served from `WebApi/wwwroot`. Unit tests live in `WebApi.Tests` (xUnit + Moq).

## Commands

```bash
dotnet build WebApi.slnx                                   # build the whole solution
dotnet run --project WebApi                                # run (launch profile "http" → http://localhost:5245, env Development)
dotnet run --project WebApi --no-launch-profile -e ASPNETCORE_ENVIRONMENT=Home     # run against the Home DB (http://localhost:5000)
dotnet run --project WebApi --no-launch-profile -e ASPNETCORE_ENVIRONMENT=School   # run against the School DB (http://localhost:5000)
dotnet test WebApi.slnx                                    # run all tests
dotnet test WebApi.Tests --filter "FullyQualifiedName~UsersControllerTests"                  # one test class
dotnet test WebApi.Tests --filter "FullyQualifiedName~UsersControllerTests.Post_WeakPassword" # one test
dotnet test WebApi.Tests --filter "Category!=Integration"                                     # fast tests only, no database
dotnet test WebApi.Tests --filter "Category=Integration"                                      # SQL Server integration tests only
```

Tests in `WebApi.Tests/Controllers` and `WebApi.Tests/Services` use mocked dependencies (including a mocked `IMapper`), so they need no database. Repository tests come in two kinds: `Repositories/Unit` uses the EF Core InMemory provider, and `Repositories/Integration` (`[Trait("Category", "Integration")]`) runs against a real SQL Server database `storeDB_Tests` that the fixture creates from `storeDBContext` and deletes afterwards. Each integration test runs in an uncommitted transaction, so its data is rolled back. The server defaults to the Home server; set the `TEST_SQL_SERVER` environment variable to use another one. All tests assert the current behavior (e.g. 204 for not found), so a deliberate behavior change means updating the matching test.

Swagger UI is at `/swagger` and the OpenAPI doc at `/openapi/v1.json`, enabled only in the `Development`, `Home` and `School` environments. `WebApi/WebApi.http` holds sample requests.

EF Core migrations: the `DbContext` lives in `Repository`, but configuration comes from `WebApi`, so always pass both:

```bash
dotnet ef migrations add <Name> --project Repository --startup-project WebApi
dotnet ef database update --project Repository --startup-project WebApi --environment Home
```

## Configuration

- The connection string `myConnectionString` is **only** in `appsettings.Home.json` and `appsettings.School.json` (per-machine SQL Server). `Development` has none, so DB calls fail unless you run with `Home`/`School` (the "IIS Express" profile uses `Home`).
- `passwordStrength` in `appsettings.json` is the minimum zxcvbn score (0–4) required when creating/updating a user.
- Logging is NLog (`WebApi/nlog.config`): Info+ goes as JSON to `WebApi/LoggerMsg/logger-<date>.txt`; Error+ is also emailed via SMTP.

## Architecture

Layered solution; each layer is its own project, with references only pointing downward:

`WebApi` (controllers, AutoMapper profile) → `Services` → `Repository` (EF Core `storeDBContext`) → `Entities`
`DTOs` is referenced only by `WebApi`.

- **DTOs ↔ Entities mapping happens only in controllers.** Services and repositories work purely with `Entities` types. All maps are in `WebApi/Mapper.cs`; when adding a DTO, add its map there. DTOs are C# `record`s with positional constructors, so computed/flattened fields (e.g. `ProductDTO.CategoryName`, `ToOrderItemDTO.ProductName`/`Price`) use `ForCtorParam`, not `ForMember`.
- DTO naming convention: `From*DTO` = request body, `To*DTO` = response, `LoginUserDTO` for login.
- Every service and repository has an `I*` interface and is registered as **Transient** in `WebApi/Program.cs`; the `DbContext` is registered Transient too. New services/repositories must be registered there.
- `storeDBContext` and the entity classes in `Entities` were scaffolded database-first with EF Core Power Tools (`efpt.config.json`, fluent API only, `DateOnly` enabled). The DB uses snake_case column names mapped in `OnModelCreating`; keep that mapping in sync if regenerating or editing entities.
- Controllers return `NoContent()` (204) when a lookup finds nothing, rather than 404 — follow the existing convention.
- Business rules live in services (e.g. `UsersService` throws on duplicate email; controllers catch and return `BadRequest(ex.Message)`). `UsersController` evaluates password strength via `PasswordsService` (zxcvbn) before calling the service; `PasswordsController` exposes that score to the front end.
- Product search (`ProductsRepository.Get`) builds a single EF query from optional filters (name, description, min/max price, `categoryIds` from the query string) and always includes `Category`, ordered by price.
