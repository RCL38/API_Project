# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Commands

.NET 10 solution (`webAPI.slnx`). There are no test projects and no lint configuration.

```
dotnet build webAPI.slnx
dotnet run --project webAPI          # launch profiles in webAPI/Properties/launchSettings.json
```

- Default URLs: `https://localhost:7081` and `http://localhost:5217`. The `https` launch profile opens `home.html`.
- Requires SQL Server. `webAPI/Program.cs` uses connection string `"home"` (`localhost\SQLEXPRESS`, database `storeDB`, Windows auth) from `webAPI/appsettings.json`. A `"school"` string also exists but is not wired up; switch by changing the key in `Program.cs`.
- Swagger UI is served at `/swagger` (OpenAPI JSON at `/openapi/v1.json`); `webAPI/webAPI.http` has sample requests.
- A static front-end lives in `webAPI/wwwroot` (`home.html`/`Home.js`, `update.html`/`Update.js`) and is served by `UseStaticFiles`.

## Architecture

Layered solution, where each layer is a separate project. References only point downward:

`webAPI` (controllers) → `Service` (business logic, AutoMapper `Mapping.cs`) → `Repository` (EF Core) → `Entities` (models). `DTO` references `Entities`; `Service` and the controllers use DTOs.

- **Entities** holds the EF models (namespace `Entity`) and also carries the `Microsoft.EntityFrameworkCore.SqlServer` package.
- **Repository** holds `storeDBContext` in `Repository/storeDBContext.cs`. It and the models in `Entities/Models/` are **scaffolded database-first** with EF Core Power Tools (`Repository/efpt.config.json`: tables Categories, Order_Item, Orders, Products, Users). Regenerate it from the database rather than hand-editing it.
- **Service** holds one `I*Service`/implementation pair per aggregate (Users, Products, Categories, Orders). All entity↔DTO mappings are registered in the single `Service/Mapping.cs` profile. `UsersService` uses `zxcvbn-core` for password strength. The minimum score is the `PasswordStrengthRequired` setting in `appsettings.json`.
- **webAPI/Program.cs** registers every repository and service by hand as `AddTransient`. A new aggregate needs its interface and implementation registered there. AutoMapper is scanned across all loaded assemblies. Logging goes through NLog (`webAPI/nlog.config`).
- Products listing (`GET api/Products`) uses 1-based `position` and `skip` (page size) query parameters. It also takes `desc`, `minPrice`, `maxPrice` and `categoryIds` filters. It is ordered by price and returns `(items, totalCount)`.
- Namespaces do not always match project names: entities are in `Entity`; the users pair is in `Repositories` (`IUsersRepository`/`UsersRepository`) and `Services` (`IUserService`/`UsersService`), while everything else uses `Repository`/`Service`. `Program.cs` imports both spellings. Check the actual `namespace` before adding `using` lines.
- Controllers inject `I*Service` plus `IMapper` and map entities to DTOs themselves (services and repositories return entities). Several controllers still contain unimplemented scaffold actions (e.g. `return "value"`, empty `Post/Put/Delete`).
