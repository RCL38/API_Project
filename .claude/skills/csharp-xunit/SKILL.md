---
name: csharp-xunit
description: 'xUnit best practices and the test list for this Web API (webAPI.slnx), with unit and integration tests. Use whenever the user asks to write, run or fix tests.'
---

# XUnit Best Practices

Your goal is to help write clear, effective unit and integration tests for this Web API with xUnit and Moq.

Adapted from https://github.com/gettop-git/web-API-StarterProject-Template/blob/main/.claude/skills/csharp-xunit/SKILL.md to this repository's projects, names and current behavior.

## Project Setup

- Use one test project: `webAPI.Tests`, added to `webAPI.slnx` (`dotnet sln webAPI.slnx add webAPI.Tests`)
- Create it with `dotnet new xunit -n webAPI.Tests`, which adds Microsoft.NET.Test.Sdk, xunit and xunit.runner.visualstudio
- Add only one more package: `Moq`
- Reference the projects `webAPI`, `Service`, `Repository`, `DTO` and `Entities`
- Add `<FrameworkReference Include="Microsoft.AspNetCore.App" />` to the test project, so controller types (`OkObjectResult`, `IConfiguration`, `NullLogger`) are available. This is part of .NET, not a NuGet package.
- AutoMapper, Entity Framework and zxcvbn-core come through the project references, so they need no package either
- Run tests with `dotnet test webAPI.slnx`
- Watch namespaces in `using` lines: entities are `Entity`; `IUserService`/`UsersService` are in `Services` and `IUsersRepository`/`UsersRepository` in `Repositories`; all other services/repositories are in `Service`/`Repository`

## Test Structure

- Name test classes after the class they test (e.g., `UsersServiceTests` for `UsersService`)
- Name tests `MethodName_Scenario_ExpectedBehavior` (e.g., `Post_ServiceReturnsNull_ReturnsBadRequest`)
- Follow the Arrange-Act-Assert pattern
- Use `[Fact]` for a single case
- Make tests `async Task` and use `await`, never `.Result`
- Use the constructor for setup and `IDisposable.Dispose()` for teardown
- Use `IClassFixture<T>` for setup shared by the tests of one class
- Use `ICollectionFixture<T>` for setup shared by several classes (the test database)

## Standard Tests

- Each test checks one behavior
- Assert only what that behavior needs
- Tests are independent and can run in any order
- Every test class also covers edge cases: empty, null, zero/negative, very long input, and errors from the layer below
- Show each test file to the user and wait for approval before writing it

## Data-Driven Tests

- Use `[Theory]` with `[InlineData]` when only the input changes
- Use `[MemberData]` when the input is an object or a list
- Give parameters clear names (e.g., `password`, `expectedScore`)

## Assertions

- `Assert.Equal` for values
- `Assert.Null` / `Assert.NotNull` for missing or found results
- `Assert.IsType<T>` for controller results (e.g., `OkObjectResult`, `NoContentResult`, `BadRequestResult`, `UnauthorizedResult`, `CreatedAtActionResult`)
- `Assert.Empty` / `Assert.Contains` / `Assert.All` for collections
- `Assert.ThrowsAsync<T>` for exceptions
- Controller return types differ in this API. Check the action's signature:
  - `IActionResult` (e.g. `UsersController.Get(id)`, `Put`, `ProductsController.Get(...)`): assert the result object directly
  - `ActionResult<T>` (e.g. `UsersController.Post`): the status is in `.Result`, e.g. `Assert.IsType<BadRequestResult>(response.Result)`
  - Plain values (`CategoriesController.Get()`, `OrdersController.Get(id)`, `ProductsController.Get(id)`): assert the returned object

## Mocking and Isolation

- Use Moq to mock the layer below the class under test:
  - Service tests mock the repositories (`Mock<IUsersRepository>`, `Mock<IProductsRepository>`, ...)
  - Controller tests mock the service (`Mock<IUserService>`, `Mock<IProductsService>`, ...)
- Do not mock AutoMapper; use the real `Service.Mapping` profile through `TestMapper.Create()` (in `Helpers/`), so the mapping is tested too
- Password strength is decided in `UsersService`, not the controller. In controller tests, make the service mock return `null` from `AddUser`/`UpdateUser` to simulate a weak password; in service tests use real passwords (zxcvbn is deterministic)
- `IConfiguration` for `UsersService`: `new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string, string?> { ["PasswordStrengthRequired"] = "3" }).Build()`
- `ILogger<UsersController>`: `NullLogger<UsersController>.Instance`
- Use `Verify` only when the call itself is the behavior (e.g., a weak password never reaches `IUsersRepository.AddUser`)

## Test Organization

- Unit tests: one class is tested alone, with mocks. No database.
- Integration tests: the real controller, service and repository work together against a real test database. No mocks.
- Mark classes with `[Trait("Category", "Unit")]` or `[Trait("Category", "Integration")]`
- Run one kind with `dotnet test webAPI.slnx --filter Category=Unit`

```
webAPI.Tests/
  Helpers/
    TestMapper.cs
  Unit/
    Services/      UsersServiceTests, ProductsServiceTests, CategoryServiceTests, OrdersServiceTests
    Controllers/   UsersControllerTests, ProductsControllerTests, CategoriesControllerTests,
                   OrdersControllerTests
    MapperTests.cs
  Integration/
    DatabaseFixture.cs, IntegrationTestBase.cs
    UsersIntegrationTests, ProductsIntegrationTests, CategoriesIntegrationTests, OrdersIntegrationTests
```

---

# Additions for This Project

## Integration Test Database

Why: integration tests must check that the real SQL queries work, so they need a real database, but never the real data.

- A separate database, `storeDB_Tests` on `localhost\SQLEXPRESS` (Windows auth, `TrustServerCertificate=True`). Never `storeDB`, and never the `"school"` server from `appsettings.json`.
- `DatabaseFixture` builds it once per test run with `EnsureDeleted()` + `EnsureCreated()`, which creates the tables from `storeDBContext`, and deletes it at the end.
- `IntegrationTestBase` opens a transaction for each test and throws it away in `Dispose()`, so every test starts with empty tables.
- Each test adds only the rows it needs with `SaveSeedAsync(...)`, which also clears what EF remembers (`ChangeTracker.Clear()`), so the code under test reads from the database.
- All integration classes use `[Collection(DatabaseCollection.Name)]`, so they never run at the same time on the same tables.
- Never assume an Id value (e.g., `1`). Use the Id that EF gave the saved row.
- SQL Server Express must run locally. Without it, only the unit tests can run.

## What These Tests Do Not Cover

Why: the tests call controller methods directly, without starting the web server (that would need another package).

- Model validation (`[EmailAddress]`, `[Required]` on `UserDtoRegister`/`UserDtoLogin`) does not run, so a wrong email is not tested.
- Routes, query-string binding (e.g. `categoryIds=1&categoryIds=2`) and JSON are not tested.
- Check these by hand in Swagger (`/swagger`) or `webAPI/webAPI.http`.

## Current Behavior the Tests Follow

Tests describe the API as it is today. If the user changes one of these, update the matching tests.

- **Users:** a missing user returns **204 No Content**; a failed login returns **401 Unauthorized**; `AddUser`/`UpdateUser` returning `null` gives **400 Bad Request**.
- **Password strength:** `AddUser` requires `ValidatePassword(...) >= PasswordStrengthRequired` (default **2** when the setting is missing). `UpdateUser` uses a hard-coded minimum of **3**. `POST api/Users/password` returns `Ok(score)`.
- **Products:** the listing returns `Ok(new { items, totalCount })` with `Product` entities (not DTOs), filtered by `desc` (description only), `minPrice`/`maxPrice` (inclusive), `categoryIds` (empty array = all), ordered by price. Paging **is implemented**: `position` is 1-based and `skip` is the page size; `totalCount` counts all matches, not just the page. `GET api/Products/{id}` returns the entity, or `null` when missing.
- **Orders:** `GET api/Orders/{id}` returns the mapped `OrderDTOGet`, or `null` when missing. `POST` takes `OrderDTOGet` and returns 201 `CreatedAtAction`. There is no validation of items, user or products yet.
- **Categories:** `GET api/Categories` returns `CategoryDTO`s (name only).

## Known Gaps (ask before testing)

These look like bugs. Do not write a test that locks them in, and do not change the code without asking. Explain the gap and ask whether to fix the code first or skip the test:

- `ProductsRepository.GetAllProducts` throws `NullReferenceException` when `categoryIds` is `null`.
- `Mapping.cs` maps `OrderItem` to `OrderItemDTO` (an empty record), but `OrderDTOGet` uses `OrderItemDto`, so `Configuration_IsValid` may fail.
- `OrdersRepository.GetOrderById` does not `Include` order items.
- `UsersController.Post` returns the `User` entity (with password) in the 201 body.

When a test fails, do not change the test to match the code. Explain the problem to the user and ask whether to fix the code or skip the test.

---

# Test List

## Unit Tests

### UsersServiceTests
- `GetUserById_ExistingId_ReturnsUser`
- `GetUserById_MissingId_ReturnsNull`
- `AddUser_StrongPassword_ReturnsSavedUser`
- `AddUser_WeakPassword_ReturnsNullAndDoesNotSave`
- `AddUser_ScoreEqualToConfiguredMinimum_IsSaved`
- `AddUser_NoPasswordSetting_UsesMinimumOf2`
- `AddUser_RepositoryThrows_ExceptionIsNotSwallowed`
- `Login_CorrectCredentials_ReturnsUser`
- `Login_WrongCredentials_ReturnsNull`
- `UpdateUser_StrongPassword_ReturnsUpdatedUser`
- `UpdateUser_ScoreBelow3_ReturnsNullAndDoesNotUpdate` (Theory)
- `ValidatePassword_WeakPassword_ReturnsLowScore` (Theory)
- `ValidatePassword_StrongPassword_ReturnsHighScore` (Theory)
- `ValidatePassword_EmptyPassword_ReturnsZero`
- `ValidatePassword_OnlySpaces_ReturnsLowScore`
- `ValidatePassword_HebrewPassword_ReturnsScoreBetween0And4` (Theory)
- `ValidatePassword_VeryLongPassword_ReturnsScoreBetween0And4`

### ProductsServiceTests
- `GetAllProducts_WithFilters_PassesFiltersToRepository`
- `GetAllProducts_ReturnsRepositoryItemsAndTotalCount`
- `GetAllProducts_MinPriceAboveMaxPrice_PassesValuesAsIs`
- `GetAllProducts_RepositoryReturnsEmpty_ReturnsEmptyAndZero`
- `GetProductById_ExistingId_ReturnsProduct`
- `GetProductById_MissingId_ReturnsNull`

### CategoryServiceTests
- `GetAllCategories_ReturnsAllCategories`
- `GetAllCategories_NoCategories_ReturnsEmpty`
- `GetAllCategories_RepositoryThrows_ExceptionIsNotSwallowed`
- `GetCategoryById_ExistingId_ReturnsCategory`
- `GetCategoryById_MissingId_ReturnsNull`

### OrdersServiceTests
- `AddOrder_ValidOrder_ReturnsSavedOrder`
- `AddOrder_RepositoryThrows_ExceptionIsNotSwallowed`
- `GetOrderById_ExistingId_ReturnsOrder`
- `GetOrderById_MissingId_ReturnsNull`
- `GetAllOrders_ReturnsAllOrders`

### UsersControllerTests
- `Get_ExistingId_ReturnsOkWithUserDto`
- `Get_MissingId_ReturnsNoContent`
- `Get_ZeroOrNegativeId_ReturnsNoContent` (Theory)
- `Post_ServiceReturnsUser_ReturnsCreatedAtGet`
- `Post_PassesMappedUserToService`
- `Post_ServiceReturnsNull_ReturnsBadRequest`
- `Login_CorrectCredentials_ReturnsOkWithUserDto`
- `Login_CorrectCredentials_PassesEmailAndPasswordToService`
- `Login_WrongCredentials_ReturnsUnauthorized`
- `Password_ReturnsOkWithServiceScore` (Theory)
- `Put_ServiceReturnsUser_ReturnsOkWithUserDto`
- `Put_PassesIdToService`
- `Put_ServiceReturnsNull_ReturnsBadRequest`

### ProductsControllerTests
- `Get_ReturnsOkWithItemsAndTotalCount`
- `Get_WithFilters_PassesFiltersToService`
- `Get_NoProducts_ReturnsOkWithEmptyItems`
- `GetById_ExistingId_ReturnsProduct`
- `GetById_MissingId_ReturnsNull`

### CategoriesControllerTests
- `Get_ReturnsCategoryDTOs`
- `Get_NoCategories_ReturnsEmptyList`

### OrdersControllerTests
- `Get_ReturnsOrderDTOGets`
- `GetById_ExistingId_ReturnsOrderDTOGet`
- `GetById_MissingId_ReturnsNull`
- `Post_ValidOrder_ReturnsCreatedAtGet`
- `Post_ValidOrder_PassesMappedOrderToService`

### MapperTests
- `Configuration_IsValid` (see Known Gaps)
- `Product_ToProductDTOFrom_MapsAllFields`
- `Product_WithCategory_ToProductDTOFrom_MapsCategoryName`
- `Category_ToCategoryDTO_MapsName`
- `UserDtoRegister_ToUser_MapsAllFields`
- `User_ToUserDto_MapsAllFields`
- `UserDto_DoesNotExposePassword`
- `UserDtoLogin_ToUserLogIn_MapsEmailAndPassword`
- `OrderDTOGet_ToOrder_MapsIdDateAndSum`
- `Order_ToOrderDTOGet_MapsIdDateAndSum`
- `NullOrder_ToOrderDTOGet_ReturnsNull`

## Integration Tests

### UsersIntegrationTests
- `Post_StrongPassword_SavesUserToDatabase`
- `Post_WeakPassword_DoesNotSaveUser`
- `Get_ExistingId_ReturnsUserFromDatabase`
- `Get_MissingId_ReturnsNoContent`
- `Login_CorrectCredentials_ReturnsOkWithUser`
- `Login_WrongPassword_ReturnsUnauthorized`
- `Login_UnknownEmail_ReturnsUnauthorized`
- `Put_ExistingId_StrongPassword_SavesChanges`

### ProductsIntegrationTests
- `Get_NoFilters_ReturnsAllSortedByPrice`
- `Get_ReturnsCategoryForEveryProduct`
- `Get_ByDescription_ReturnsMatchingProducts`
- `Get_ByPriceRange_ReturnsProductsInRangeIncludingBounds` (Theory)
- `Get_MinPriceAboveMaxPrice_ReturnsEmptyList`
- `Get_BySingleCategory_ReturnsOnlyThatCategory`
- `Get_ByMultipleCategories_ReturnsAllOfThem`
- `Get_UnknownCategory_ReturnsEmptyList`
- `Get_CombinedFilters_AppliesAllOfThem`
- `Get_EmptyCategoryArray_ReturnsAll`
- `Get_SecondPage_ReturnsOnlyThatPage`
- `Get_SecondPage_TotalCountCountsAllMatches`
- `Get_PositionPastLastPage_ReturnsEmptyItems`
- `GetById_ExistingId_ReturnsProduct`
- `GetById_MissingId_ReturnsNull`

### CategoriesIntegrationTests
- `Get_ReturnsSavedCategories`
- `Get_EmptyTable_ReturnsEmptyList`

### OrdersIntegrationTests
- `Post_WithItems_SavesOrderAndItems`
- `GetById_ExistingId_ReturnsOrder`
- `GetById_MissingId_ReturnsNull`
- `Get_ReturnsAllSavedOrders`
