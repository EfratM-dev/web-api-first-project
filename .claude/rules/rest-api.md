# REST API Rules

Always follow REST API principles when designing or changing endpoints:

- **Resources, not actions:** routes name resources with plural nouns (`api/Products`, `api/Orders/{id}`), never verbs (`api/GetProducts`, `api/Orders/create`). Express relationships through nesting only one level deep (`api/Users/{userId}/Orders`).
- **HTTP verbs by meaning:**
  - `GET` reads and never changes state.
  - `POST` creates a new resource.
  - `PUT` replaces an existing resource; `PATCH` updates part of it.
  - `DELETE` removes a resource.
- **Idempotency:** `GET`, `PUT` and `DELETE` must give the same result when repeated; only `POST` may create something new on each call.
- **Status codes that match the outcome:**
  - `200 OK` with a body for successful reads and updates that return data.
  - `201 Created` with a `Location` header (`CreatedAtAction`) for successful creation.
  - `204 No Content` for successful updates or deletes with nothing to return.
  - `400 Bad Request` for invalid input or broken business rules.
  - `401 Unauthorized` / `403 Forbidden` for authentication and permission failures.
  - `409 Conflict` for conflicts such as a duplicate unique value.
  - For a resource that doesn't exist, follow the project's current convention in `CLAUDE.md`.
- **Filtering, sorting and paging through the query string**, not the path: `GET api/Products?minPrice=10&categoryIds=1&categoryIds=2`.
- **Route parameters for identity**, request body for data: the `id` comes from the route (`PUT api/Users/{id}`), not from the body.
- **Stateless requests:** each request carries everything needed to handle it; don't rely on server-side session state.
- **Consistent JSON contracts:** request and response bodies are DTOs, never entities, and the same resource always has the same response shape.
- **Keep existing routes stable:** don't rename or change the shape of an existing endpoint without asking, since the front end in `wwwroot` depends on it.
