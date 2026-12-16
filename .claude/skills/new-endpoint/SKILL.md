---
name: new-endpoint
description: Step-by-step workflow for adding a new endpoint or resource to this ASP.NET Core Web API (controller, service, repository, DTO, AutoMapper, DI). Use this whenever the user asks to add, create or extend an endpoint, controller, API route or CRUD action, for example "add an endpoint for Reviews", "add GET by category to products" or "I need a DELETE for orders", even if they don't say "endpoint".
---

# Adding a new endpoint

Adapted from https://github.com/gettop-git/web-API-StarterProject-Template/blob/main/.claude/skills/new-endpoint/SKILL.md to this repository's projects and names.

This API is layered: Controller (`webAPI`) -> Service (`Service`) -> Repository (`Repository`) -> EF Core (`storeDBContext`), with DTO records (`DTO`) at the API boundary mapped by AutoMapper. A new endpoint usually touches every layer, so follow these steps in order.

## Step 0: New table? (only for a new resource)

The entities in `Entities/Models/` and `Repository/storeDBContext.cs` are scaffolded database-first with EF Core Power Tools (`Repository/efpt.config.json`). Do not hand-write a new entity or `DbSet`.

- If the resource needs a new table or column, tell the user what to add in SQL Server (`storeDB`), ask them to add the table to `efpt.config.json` and regenerate with EF Core Power Tools, and wait until they confirm.

## Step 1: Plan the DTO with the user (stop here)

The user wants to design every DTO together, so do not write any code before this step is finished.

1. Read the relevant entity in `Entities/Models/` and the existing DTOs in `DTO/` for that resource.
2. Propose the DTOs as C# positional records in namespace `DTO`, following the existing convention in this project (see `UserDTO.cs`, `OrderDTO.cs`):
   - An input DTO for POST/PUT, named for its use (e.g. `UserDtoRegister`, `OrderDTOCreate`). No `Id`, no server-computed fields.
   - An output DTO (e.g. `UserDto`, `OrderDTOGet`, `CategoryDTO`). Includes `Id`, and names from related tables (e.g. `CategoryName`, `ProductName`) instead of whole nested entities.
3. For each field, say briefly why it is included or left out (e.g. "Password is not in the response").
4. Ask the user to approve or change the DTO, and wait for their answer.

If an existing DTO already fits, propose reusing it, and still ask.

## Step 2: Show the full plan and get approval

The user approves every code change. List the files you will create or edit and show the code for each, then wait for approval before writing anything.

## Step 3: Write the layers

Namespaces: new code uses `Repository` and `Service`. The users pair is the exception (`Repositories`, `Services`); check the actual `namespace` before adding `using` lines.

### Repository (`Repository/`)
- Add the method to `IXRepository` and implement it in `XRepository`.
- Inject `storeDBContext` through the constructor into a private field `_dbContext`.
- Use async EF Core calls: `ToListAsync`, `FirstOrDefaultAsync`, `FindAsync`, `AddAsync`, `SaveChangesAsync`. Return `Task<T>`.
- Use `.Include(...)` when the response DTO needs data from a related table.
- Filter, sort and page in the query before `ToListAsync` (see `ProductsRepository.GetAllProducts`).

### Service (`Service/`)
- Add the method to `IXService` and implement it in `XService`, injecting `IXRepository`.
- Business rules and validation go here, not in the controller or repository (e.g. password strength in `UsersService`, using `PasswordStrengthRequired` from `IConfiguration`).
- `async`/`await` whenever the method awaits a repository call.

### Controller (`webAPI/Controllers/`)
- `[Route("api/[controller]")]`, `[ApiController]`, plural resource name, inherit `ControllerBase`.
- Inject `IXService` and `IMapper` into private fields (`_service`, `_mapper`).
- Actions are `async Task<ActionResult<XDto>>` (or `ActionResult<IEnumerable<...>>`).
- Follow REST for new actions:

| Action | Verb + route | Success | Failure |
|---|---|---|---|
| Get all | `GET api/x` | 200 `Ok(list)` | 200 with an empty list |
| Get by id | `GET api/x/{id}` | 200 `Ok(dto)` | 404 `NotFound()` |
| Create | `POST api/x` | 201 `CreatedAtAction(nameof(Get), new { id }, dto)` | 400 `BadRequest(...)` |
| Update | `PUT api/x/{id}` | 200 `Ok(dto)` or 204 `NoContent()` | 404 / 400 |
| Delete | `DELETE api/x/{id}` | 204 `NoContent()` | 404 `NotFound()` |

- Existing Users actions use 204 for a missing user and 401 for a failed login. When extending `UsersController`, follow its existing codes and point out the difference to the user rather than changing them.
- Map request DTO -> entity before calling the service, and entity -> response DTO before returning. Never return entities from a controller.
- Replace the scaffold stub of the same verb (`return "value"`, empty `void Post([FromBody] string value)`) instead of adding a second action next to it.

## Step 4: AutoMapper (`Service/Mapping.cs`)

- All maps live in the single `Mapping` profile. Add a `CreateMap<Entity, XDto>().ReverseMap()` for each new DTO, grouped with the other maps of that resource.
- DTOs are positional records, so map derived fields with `ForCtorParam`, for example:
  `.ForCtorParam("CategoryName", opt => opt.MapFrom(src => src.Category.CategoryName))`.

## Step 5: Register with DI (`webAPI/Program.cs`)

For a new resource, register both layers with transient lifetime, next to the existing registrations:

```csharp
builder.Services.AddTransient<IXRepository, XRepository>();
builder.Services.AddTransient<IXService, XService>();
```

Skip this if the repository and service are already registered. A missing registration only fails at runtime.

## Step 6: Check

- Run `dotnet build webAPI.slnx` and fix any errors.
- Add a sample request for each new route to `webAPI/webAPI.http`.
- Tell the user which files changed and which routes were added, and suggest trying them in Swagger (`/swagger`) or `webAPI/webAPI.http`.
- If a `webAPI.Tests` project exists, suggest tests for the new action following the `csharp-xunit` skill.

## Clean code throughout

Clear names, short single-purpose methods, no commented-out code, no duplicated logic, consistent `_field` naming. Do not change unrelated code; if you notice a problem elsewhere, mention it instead of fixing it.
