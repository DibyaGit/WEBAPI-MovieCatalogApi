# Online Movie Catalog REST API

A production-ready RESTful Web API for an online movie catalog built with ASP.NET Core. The application manages movies and their associated directors using an Entity Framework Core In-Memory database, incorporating data validation, resource associations, DTO-based isolation, and asynchronous database actions.

## Technology Stack

- **Framework**: .NET 10.0
- **Database Provider**: Entity Framework Core In-Memory (`Microsoft.EntityFrameworkCore.InMemory`)
- **API Engine**: ASP.NET Core Controller-based API
- **Tooling**: .NET Core CLI, standard OpenAPI/Swagger support

## Architecture Highlights

- **Asynchronous Operations**: All controller actions utilize asynchronous database I/O (`async`/`await`) to optimize request throughput and server resource utilization.
- **Resource Associations**: Implements relational constraints mapping movies to directors with cascading deletions. Queries resolve and include relation payloads via explicit `.Include(m => m.Director)` specifications.
- **DTO Decoupling**: Database entities are isolated from the client-facing API contract using Data Transfer Objects (DTOs) for create, update, and retrieve payloads.
- **Data Validation**: Strict model validation rules are applied using declarative data annotations (`[Required]`, `[Range]`, `[StringLength]`).
- **REST Compliance**: Adheres to standard REST principles using appropriate HTTP methods (GET, POST, PUT, DELETE) and explicit attribute-based routing structures.

---

## API Endpoints

### 1. Directors Endpoints (`/api/directors`)

| HTTP Method | Route | Description | Expected Request Body | Success Status | Error Statuses |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **GET** | `/api/directors` | Retrieve all directors | None | `200 OK` | - |
| **GET** | `/api/directors/{id}` | Retrieve a director by ID | None | `200 OK` | `404 Not Found` |
| **POST** | `/api/directors` | Create a new director | `{ "name": "Denis Villeneuve" }` | `201 Created` | `400 Bad Request` |
| **PUT** | `/api/directors/{id}` | Update an existing director | `{ "name": "Denis Villeneuve (Updated)" }` | `204 No Content` | `400 Bad Request`, `404 Not Found` |
| **DELETE** | `/api/directors/{id}` | Delete a director and all their movies | None | `204 No Content` | `404 Not Found` |
| **GET** | `/api/directors/{directorId}/movies` | Retrieve all movies by a director | None | `200 OK` | `404 Not Found` |

### 2. Movies Endpoints (`/api/movies`)

| HTTP Method | Route | Description | Expected Request Body | Success Status | Error Statuses |
| :--- | :--- | :--- | :--- | :--- | :--- |
| **GET** | `/api/movies` | Retrieve all movies | None | `200 OK` | - |
| **GET** | `/api/movies/{id}` | Retrieve a specific movie by ID | None | `200 OK` | `404 Not Found` |
| **POST** | `/api/movies` | Create a new movie (valid director required) | `{ "title": "Dune", "releaseYear": 2021, "directorId": 1 }` | `201 Created` | `400 Bad Request` |
| **PUT** | `/api/movies/{id}` | Update an existing movie | `{ "title": "Dune: Part One", "releaseYear": 2021, "directorId": 1 }` | `204 No Content` | `400 Bad Request`, `404 Not Found` |
| **DELETE** | `/api/movies/{id}` | Delete a movie by ID | None | `204 No Content` | `404 Not Found` |

---

## Local Setup & Development

### 1. Prerequisites
- Download and install the [.NET 10.0 SDK](https://dotnet.microsoft.com/download).

### 2. Clone the Repository
```bash
git clone <repository-url>
cd <repository-directory>
```

### 3. Build the Solution
```bash
dotnet build
```

### 4. Run the API Locally
To start the development server using the HTTP profile (without HTTPS redirection for ease of API client testing):
```bash
dotnet run --project MovieCatalogApi --launch-profile http
```
The application will listen on:
- **Local URL**: `http://localhost:5283/api`

### 5. Interactive Testing
- When running in the `Development` environment, you can access the OpenAPI specification at `/api/openapi/v1.json` or query endpoints directly using Postman, Fiddler, or curls.
- The database is initialized and seeded with sample data (e.g., Christopher Nolan, Steven Spielberg, Quentin Tarantino, and associated movies) at startup for immediate testing.
