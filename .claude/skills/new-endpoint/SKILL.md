---
name: new-endpoint
description: Create a new API endpoint in this ASP.NET Core store API, across all layers (controller, service, repository, DTOs, AutoMapper, DI registration). Use this skill whenever the user asks to add, create or expose an endpoint, route, action, API call, GET/POST/PUT/DELETE, or a new resource/controller (e.g. "add an endpoint to get orders by user", "I need a DELETE for products", "add Reviews to the API"), even if they don't say the word "endpoint".
---

# New endpoint

Build a new endpoint through every layer of the solution, following the conventions in `CLAUDE.md`, `.claude/rules/clean-code.md` and `.claude/rules/rest-api.md`.

The one hard stop in this workflow is the DTO: **always stop and plan the DTO together with the user before writing any code.** The DTO is the public contract of the API, so the user wants to decide its shape themselves rather than discover it afterwards.

## Step 1: Understand the request

Work out:
- The HTTP verb and route (e.g. `GET api/Orders/user/{userId}`).
- Whether it extends an existing resource (add an action to an existing controller, service and repository) or is a brand-new resource (new controller, service, repository, and maybe a new entity).
- Which entity or entities it touches.

Read the related files before proposing anything: the entity in `Entities/`, the existing DTOs in `DTOs/`, `WebApi/Mapper.cs`, and the existing controller/service/repository for that resource. If something about the behavior is unclear (filters, sorting, what to return when nothing is found), ask in Step 2 together with the DTO questions.

## Step 2: STOP — plan the DTO with the user

Do not write or edit any code yet. Present a DTO proposal and wait for the user's answer. Include:

1. **Can an existing DTO be reused?** Check `DTOs/` first; say which one fits, or why none does.
2. **The proposed records**, written out as code, following the naming convention:
   - `From<Name>DTO` for the request body
   - `To<Name>DTO` for the response
   (A DTO used in both directions, like `CategoryDTO`, has no prefix.)
3. **Each field**: where it comes from on the entity, and why it is included. Point out entity fields you deliberately left out (e.g. `Password` must never be in a response DTO).
4. **Flattened fields** from related entities (e.g. `CategoryName` from `Product.Category`): these need `ForCtorParam` in the mapping and an `.Include(...)` in the repository query.
5. **Validation attributes** for request DTOs (`[Required]`, `[EmailAddress]`, `[Range]`, …).

Then ask clearly, e.g. "Does this DTO look right, or would you like to change any fields?" and end your turn. Only continue once the user approves. If they change something, show the updated version and confirm again if the change was significant.

## Step 3: Implement, bottom-up

Work from the data layer up so each layer compiles against the one below it.

### Repository (`Repository/`)
- Add the method to `I<Resource>Repository` and implement it in `<Resource>Repository`.
- Use EF Core's async methods (`ToListAsync`, `FirstOrDefaultAsync`, `AnyAsync`, `AddAsync`, `SaveChangesAsync`) and `await` them.
- `FindAsync` does not load navigation properties. If the DTO has flattened fields, query with `.Include(...)` and `FirstOrDefaultAsync` instead.
- Data access only — no business rules here.

### Service (`Services/`)
- Add the method to `I<Resource>Service` and implement it in `<Resource>Service`.
- Business rules go here (e.g. checking for duplicates and throwing a specific exception).
- Services work only with `Entities` types, never DTOs.

### DTOs (`DTOs/`)
- Add the records exactly as approved in Step 2, as positional `record`s in the matching `<Resource>DTO.cs` file.

### AutoMapper (`WebApi/Mapper.cs`)
- Add a `CreateMap` for every DTO ↔ entity direction you use.
- For flattened fields on record DTOs, use `.ForCtorParam(nameof(XDTO.Field), opt => opt.MapFrom(...))`, not `ForMember` — records are built through their constructor.
- Mapping happens only in the controller: `mapper.Map<ToXDTO>(entity)` on the way out, `mapper.Map<X>(fromDto)` on the way in.

### Controller (`WebApi/Controllers/`)
- Inject dependencies through the constructor as interfaces (`IXService`, `IMapper`, `ILogger<T>` if needed) into `private readonly` fields. Never `new` up a service.
- Make the action `async Task<ActionResult<ToXDTO>>` (or `Task<IActionResult>` when there's no body) and `await` the service call.
- Follow the existing response conventions:
  - Lookup found nothing → `NoContent()` (204), not 404.
  - Successful create → `CreatedAtAction(nameof(Get), new { id = ... }, dto)`.
  - Business-rule failure → catch the specific exception and return `BadRequest(ex.Message)`.

### DI registration (`WebApi/Program.cs`)
- For every new interface/implementation pair, add a **Transient** registration next to the existing ones:
  ```csharp
  builder.Services.AddTransient<IReviewsRepository, ReviewsRepository>();
  builder.Services.AddTransient<IReviewsService, ReviewsService>();
  ```
- New methods on existing classes need no new registration.

## When to use async/await

Use `async`/`await` for anything that does I/O — every database call, all the way up from repository to controller — so request threads aren't blocked. Don't make a method async when it does no I/O (e.g. a pure calculation like the zxcvbn password score); a synchronous method is clearer there. Never block on async code with `.Result` or `.Wait()`.

New async methods end in `Async`, per the clean-code rules. Don't rename existing methods unless the user asks.

## New entity or table

If the endpoint needs a table that doesn't exist yet, add the entity and its mapping in `storeDBContext.OnModelCreating` (snake_case column names, like the existing ones), then give the user the migration commands from `CLAUDE.md` rather than running them, since they change the database.

## Step 4: Verify and report

- Run `dotnet build WebApi.slnx` and fix any errors or new warnings.
- If it helps, add a sample request to `WebApi/WebApi.http`.
- Summarize for the user: the route, the files changed in each layer, the DI registrations added, and any migration they still need to run.
