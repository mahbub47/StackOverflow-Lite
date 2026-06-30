# StackOverflow Lite

A lightweight, backend-only clone of StackOverflow built with **ASP.NET Core (.NET 10)**, following **Clean Architecture** and **CQRS** principles. It supports user registration/authentication, posting and answering questions, tagging, voting, and reputation tracking, all exposed through a RESTful API documented with Swagger/OpenAPI.

---

## Tech Stack

- **.NET 10 / ASP.NET Core Web API**
- **PostgreSQL** — primary relational data store
- **Entity Framework Core (Npgsql)** — schema, migrations, and write-side persistence
- **Dapper** — optimized raw-SQL reads on the query side
- **MediatR** — CQRS command/query dispatching
- **FluentValidation** — request validation pipeline behavior
- **ErrorOr** — functional, exception-free error handling
- **ASP.NET Core Identity + JWT Bearer Authentication**
- **Redis** (`Microsoft.Extensions.Caching.StackExchangeRedis`) — distributed caching layer (see [Redis & Docker note](#redis-caching--docker-note) below)
- **Swagger / OpenAPI** — interactive API documentation
- **Docker / Docker Compose** — containerized environment (Postgres + Redis + API)

---

## Architecture

The solution follows **Clean Architecture**, separated into four projects:

```
StackOverflow-Lite/
├── Src/
│   ├── StackOverflow-Lite.Domain/          # Entities, enums — no external dependencies
│   ├── StackOverflow-Lite.Application/     # CQRS commands/queries, handlers, validators, DTOs, contracts
│   ├── StackOverflow-Lite.Infrastructure/  # EF Core, Dapper, Identity, JWT, Redis implementations
│   └── StackOverflow-Lite.Host/            # ASP.NET Core Web API — controllers, DI composition, Program.cs
├── Dockerfile
├── docker-compose.yaml
└── .env
```

- **Domain** has no dependencies on anything else — pure entities (`Question`, `Answer`, `Tag`, `Vote`, `UserReputation`, etc.).
- **Application** depends only on Domain. It defines `ICommand`/`IQuery` abstractions, MediatR pipeline behaviors (validation, transactions), and feature folders for `Auth`, `User`, `Questions`, `Answers`, and `Votes`.
- **Infrastructure** implements the contracts defined in Application — `ApplicationDbContext` (EF Core), `SqlConnectionFactory` (Dapper), `JwtTokenService`, `RedisCacheService`, and ASP.NET Core Identity setup.
- **Host** wires everything together via `Program.cs` and exposes the HTTP API through controllers.

---

## Why both EF Core *and* Dapper?

This project deliberately uses a **hybrid persistence strategy**:

| Layer | Tool | Used for |
|---|---|---|
| Writes (Commands) | **EF Core** | Creating/updating/deleting `Questions`, `Answers`, `Votes`, change tracking, migrations |
| Reads (Queries) | **Dapper** | Fetching data for `GetAllQuestions`, `GetQuestionAnswers`, `GetUserQuestions`, etc. |

EF Core's change tracker and `DbSet` navigation properties are great for writes and keeping the domain model consistent, but they are notoriously easy to misuse on the read side. If you load a list of questions and then lazily/eagerly resolve each question's author, tags, and answer count one-by-one, EF Core fires a separate query per row — the classic **N+1 query problem**. For example, fetching 50 questions could silently turn into 150+ round trips to the database (1 for the questions, then N more for related authors, tags, and votes).

To avoid this, every **read/query handler** in this project (`GetAllQuestionQueryHandler`, `GetQuestionAnswesQueryHandler`, etc.) bypasses the EF Core change tracker entirely and uses **Dapper with a single, hand-written, joined SQL query** (with `GROUP BY` / `STRING_AGG` for aggregating tags and vote scores) to fetch everything needed in **one round trip**. This keeps read endpoints fast and predictable regardless of how much related data is involved, while EF Core is still used where it shines — transactional writes and schema management via migrations.

In short: **EF Core for writes and schema, Dapper for reads** — giving you the productivity of an ORM without paying its N+1 tax on the most frequently hit endpoints.

---

## Redis Caching & Docker Note

This project is **fully dockerized** — the `Dockerfile` and `docker-compose.yaml` build and run the API together with PostgreSQL and Redis containers, and a `RedisCacheService` (`ICacheService`) is already implemented and registered in DI for distributed caching.

However, while wiring up Redis-backed caching on a few of the read endpoints, those endpoints started behaving inconsistently (stale/incorrect responses) under the containerized Redis setup. Rather than ship something unreliable, **the Redis caching calls inside the query handlers have been commented out/removed for now** — the rest of the application (including the Redis container, the `ICacheService` implementation, and its DI registration) is left in place for future re-enablement.

**Because of this, the project should currently be run manually using the .NET CLI rather than via `docker compose up`.** The `Dockerfile` and `docker-compose.yaml` themselves work correctly and build/run successfully — they're included so the containerized setup can be revisited and the caching issue fixed — but for now, please follow the **manual setup** instructions below instead of Docker Compose.

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [PostgreSQL](https://www.postgresql.org/download/) (local install, or run just the `postgres` service via Docker — see note below)
- (Optional) [Redis](https://redis.io/download) — not required to run the app currently, since caching calls are disabled, but the infrastructure is wired up for it

> 💡 You can still use Docker for **just the database**, even though the full `docker compose up` flow for the API is not recommended right now:
> ```bash
> docker compose up postgres -d
> ```
> This spins up Postgres only, while you run the API itself with the .NET CLI.

---

## Getting Started (Manual / .NET CLI)

### 1. Clone the repository

```bash
git clone <repository-url>
cd StackOverflow-Lite
```

### 2. Configure your settings

Update `Src/StackOverflow-Lite.Host/appsettings.Development.json` with your local connection strings (defaults shown below already point to a local Postgres/Redis instance):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Username=postgres;Password=MyPGServer;Database=stackOverflowLite",
    "Redis": "localhost:6379"
  },
  "JwtSettings": {
    "Secret": "<your-secret-key>",
    "Issuer": "StackOverflow-Lite.IdentityServer",
    "Audience": "StackOverflow-Lite.App",
    "ExpiryInDays": 3
  }
}
```

A reference `.env` file (used only by the Docker Compose setup) is also included if you want to keep credentials consistent.

### 3. Restore dependencies

```bash
dotnet restore
```

### 4. Apply database migrations

Migrations are applied **automatically on startup** (see `Program.cs` / `DatabaseMigrationHostedService`), so as long as Postgres is reachable, simply running the project is enough. If you'd like to apply them manually instead:

```bash
dotnet ef database update --project Src/StackOverflow-Lite.Infrastructure --startup-project Src/StackOverflow-Lite.Host
```

### 5. Run the API

```bash
dotnet run --project Src/StackOverflow-Lite.Host
```

The API will start at:
- `https://localhost:7197` (HTTPS)
- `http://localhost:5204` (HTTP)

Swagger UI opens automatically at `/swagger`, where you can explore and test every endpoint.

---

## Running via Docker (build works, but **not currently recommended for full use** — see note above)

The Dockerfile and docker-compose.yaml are included and build/run successfully end-to-end (Postgres + Redis + API all come up correctly):

```bash
docker compose up --build
```

The API will be available at `http://localhost:7197`. Use this only if you want to verify the container build itself — for actually exercising the application's endpoints reliably, use the manual `dotnet run` flow described above until the Redis caching issue is resolved.

---

## Authentication

Most endpoints require a JWT bearer token. The flow is:

1. `POST /api/user-registration` — register a new account
2. `POST /api/auth/login` — log in and receive a JWT
3. Pass the token as `Authorization: Bearer <token>` on subsequent requests

`UserRegistrationController` and `AuthController` are the only controllers marked `[AllowAnonymous]`; every other controller inherits `[Authorize]` from `BaseApiController`.

---

## API Endpoints

### Auth & Users
| Method | Route | Description |
|---|---|---|
| POST | `/api/user-registration` | Register a new user |
| POST | `/api/auth/login` | Log in and receive a JWT |
| GET | `/api/users/{userId}` | Get a user's profile by ID |
| GET | `/api/users/profile/{username}` | Get a user's profile by username |

### Questions
| Method | Route | Description |
|---|---|---|
| GET | `/api/questions` | Get all questions |
| GET | `/api/questions/search?tags=...` | Search questions by tags |
| GET | `/api/questions/{questionId}` | Get a single question's details |
| GET | `/api/questions/myquestions` | Get the current user's questions |
| POST | `/api/questions` | Post a new question |
| PATCH | `/api/questions/{questionId}` | Update a question |
| DELETE | `/api/questions/{questionId}` | Delete a question |

### Answers
| Method | Route | Description |
|---|---|---|
| GET | `/api/questions/{questionId}/answers` | Get all answers for a question |
| GET | `/api/answers/myanswers` | Get the current user's answers |
| POST | `/api/questions/{questionId}/answers` | Post an answer to a question |
| PATCH | `/api/answers/{answerId}` | Update an answer |
| PATCH | `/api/answers/questions/{questionId}/answers/{answerId}/accept/{isAccepted}` | Accept/unaccept an answer |
| DELETE | `/api/answers/{answerId}` | Delete an answer |

### Votes
| Method | Route | Description |
|---|---|---|
| POST | `/api/votes/question/{questionId}` | Upvote/downvote a question |
| POST | `/api/votes/answer/{answerId}` | Upvote/downvote an answer |
| GET | `/api/votes/question/{questionId}` | Get a question's vote score |
| GET | `/api/votes/answer/{answerId}` | Get an answer's vote score |

---

## Project Highlights

- **CQRS with MediatR** — every use case is an isolated `Command`/`Query` + `Handler` + `Validator`
- **Pipeline behaviors** — `ValidationBehavior` (FluentValidation) and `TransactionBehavior` wrap every command automatically
- **ErrorOr** for railway-oriented, exception-free error handling instead of throwing exceptions for expected failure cases
- **Tenant-safe, N+1-free reads** via raw Dapper SQL on the query side (see above)
- **JWT-based authentication** with ASP.NET Core Identity

---

## Known Issues / Roadmap

- ⚠️ Redis-backed response caching is implemented (`RedisCacheService`) and registered in DI, but currently **disabled** in query handlers due to inconsistent behavior when run through Docker Compose. Re-enabling and fixing this is the top item on the roadmap.
- Once the caching issue is resolved, `docker compose up` will become the recommended way to run the full stack again.