# Clean Code Rules

Always follow clean code best practices when writing or changing code:

- **Meaningful names:** descriptive, intention-revealing names; PascalCase for types/methods/properties, camelCase for locals/parameters, `_camelCase` for private fields. Async methods end in `Async`. No abbreviations or single-letter names (except trivial lambdas).
- **Small, single-purpose methods and classes:** one responsibility each; extract helpers instead of growing long methods. Keep each layer to its job (controllers: HTTP + mapping; services: business rules; repositories: data access only).
- **Depend on abstractions:** inject interfaces through the constructor; never `new` up services (e.g. `PasswordsService`) inside controllers. Mark injected fields `private readonly`.
- **No duplication (DRY):** shared logic (e.g. password-strength checks) goes in one place, not copied across actions.
- **Explicit error handling:** throw specific exception types rather than bare `Exception`; don't swallow exceptions; log errors through `ILogger`.
- **No magic values:** read settings from configuration or named constants.
- **Clean up:** no commented-out code, unused `using`s, unused fields/parameters, or template boilerplate comments.
- **Respect nullability:** the projects have `<Nullable>enable</Nullable>`; return `T?` where a value can be missing and handle it, rather than ignoring warnings.
- **Comments explain *why*, not *what*:** prefer self-explanatory code over comments.
- **Keep the code consistent** with the existing conventions in `CLAUDE.md`; when touching a file, leave it cleaner than you found it, but don't refactor unrelated code without asking.
