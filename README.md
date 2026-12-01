# Work Item API

An ASP.NET Core Web API (.NET 8) in `WorkItems.Api`. It has one resource, **Projects**, kept in memory, so the data is lost when the app restarts. Swagger UI is available in Development at `/swagger`.

```bash
dotnet run --project WorkItems.Api
```

(The console app in `WorkItemTracker/` is a separate project with its own [README](WorkItemTracker/README.md).)

## Endpoints

Every error body uses the standard `ProblemDetails` format. A validation error lists the wrong field under `errors`.

| Method | Route | Status | Why |
|---|---|---|---|
| GET | `/api/projects` | 200 | Returns a page of projects, with `totalCount` and `totalPages`. Filter with `name`, sort with `sortBy` (`name` or `createdAt`), page with `page` and `pageSize`. |
| GET | `/api/projects` | 400 | A query value is invalid: `page` below 1, `pageSize` outside 1-100, or not a number. |
| GET | `/api/projects` | 500 | Unexpected server error. |
| GET | `/api/projects/{id}` | 200 | The project exists. |
| GET | `/api/projects/{id}` | 400 | `id` is not a number. |
| GET | `/api/projects/{id}` | 404 | No project has that id. |
| GET | `/api/projects/{id}` | 500 | Unexpected server error. |
| POST | `/api/projects` | 201 | Project created. The server assigns `id` and `createdAt`, and the `Location` header points to it. |
| POST | `/api/projects` | 400 | `name` is missing, empty, longer than 100 characters, or the JSON is malformed. |
| POST | `/api/projects` | 415 | The request is not sent as `application/json`. |
| POST | `/api/projects` | 500 | Unexpected server error. |
| PATCH | `/api/projects/{id}` | 200 | Project renamed. |
| PATCH | `/api/projects/{id}` | 400 | `id` is not a number, or `name` is invalid (same rules as POST). |
| PATCH | `/api/projects/{id}` | 404 | No project has that id. |
| PATCH | `/api/projects/{id}` | 415 | The request is not sent as `application/json`. |
| PATCH | `/api/projects/{id}` | 500 | Unexpected server error. |
| DELETE | `/api/projects/{id}` | 204 | Project deleted, with no body. |
| DELETE | `/api/projects/{id}` | 400 | `id` is not a number. |
| DELETE | `/api/projects/{id}` | 404 | No project has that id, or it was already deleted. |
| DELETE | `/api/projects/{id}` | 500 | Unexpected server error. |
