# Architecture rules

- Project references point downward only: `webAPI` → `Service` → `Repository` → `Entities`. `DTO` references `Entities`. Never add an upward reference (e.g. `Repository` → `Service`).
- Controllers call services only. They never use `storeDBContext` or a repository directly.
- Services call repositories. Repositories are the only code that touches `storeDBContext`.
- Every new repository and service must be registered in `webAPI/Program.cs` as `builder.Services.AddTransient<IXxx, Xxx>();`. A missing registration fails at runtime, not at build time.
- AutoMapper profiles are found by assembly scan; put new maps in `Service/Mapping.cs`, don't create a second profile.
- Namespaces do not match project names everywhere. Check before adding a `using`:
  - Entities: `Entity`
  - Repository project: `Repository`, but `IUsersRepository`/`UsersRepository` are in `Repositories`
  - Service project: `Service`, but `IUserService`/`UsersService` are in `Services`
  - DTOs: `DTO`; controllers: `webAPI.Controllers`
- New code uses the majority namespace (`Repository`, `Service`).
- Use `async`/`await` with `Task<T>` end to end (controller → service → repository).
- After any change, run `dotnet build webAPI.slnx`. There are no tests.
