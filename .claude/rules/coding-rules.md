# Coding rules

These rules apply to every piece of code written in this project.

Adapted from https://github.com/gettop-git/web-API-StarterProject-Template/blob/main/.claude/rules/coding-rules.md.

## Approval
- Do not change code or config files without the user's approval. Show the proposed change first and wait for a yes.

## REST API principles
- Resource-based, plural routes: `api/Products`, `api/Products/{id}`. No verbs in routes (not `api/getProducts`).
- Use the HTTP verb that matches the action: GET reads, POST creates, PUT replaces, DELETE removes.
- Return the correct status code:
  - 200 OK: successful read or update.
  - 201 Created: successful create, via `CreatedAtAction` with the new resource's id.
  - 204 No Content: successful delete.
  - 400 Bad Request: invalid input.
  - 404 Not Found: the requested resource does not exist.
- Existing exceptions in this project, keep them as they are unless the user asks to change them:
  - `GET api/Users/{id}` for a missing id returns 204 No Content.
  - A failed `POST api/Users/login` returns 401 Unauthorized.
  - `POST api/Users` and `PUT api/Users/{id}` return 400 when the password is too weak.
  - `GET api/Orders/{id}` and `GET api/Products/{id}` return `null` for a missing id, which ASP.NET sends as 204 No Content.
  - `POST api/Users/password` is an action-style route that returns the password score.
- Controllers take and return DTOs, never entities. Some existing actions (`ProductsController`, `UsersController.Post`, `OrdersController.Post`) still return entities; do not copy that into new code, and mention it rather than changing it unasked.

## Clean code
- Clear, descriptive names for classes, methods and variables.
- Small methods that each do one thing.
- No dead or commented-out code.
- No duplicated logic: extract shared code instead of copying it.
- Private fields are named `_name` and injected through the constructor.
- Use `async`/`await` for every database or I/O call.
- Do not change unrelated code; if you notice a problem elsewhere, mention it instead of fixing it.

## New endpoints and tests
- To add a new endpoint, use the `new-endpoint` skill (`.claude/skills/new-endpoint/SKILL.md`).
- To write, run or fix tests, use the `csharp-xunit` skill (`.claude/skills/csharp-xunit/SKILL.md`).
