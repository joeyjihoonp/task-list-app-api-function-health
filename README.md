# Task List API

A RESTful task management API built with .NET Core, SQLite, and JWT authentication.

## Quick Start

### Prerequisites

- Docker and Docker Compose
- Make (for Makefile)

### Setup

```bash
git clone https://github.com/joeyjihoonp/task-list-app-api-function-health.git
cd task-list-app-api-function-health
cp .env.example .env
# Edit .env and set Jwt__Key (minimum 32 characters)
```

### Run

```bash
make migrate   # Apply database migrations (MUST BE RAN FIRST)
make up        # Start the API
make test      # Run tests (27 tests)
make down      # Stop
```

API available at `http://localhost:5098`

Swagger UI at `http://localhost:5098/swagger`

## API Endpoints

| Method | Endpoint | Description | Auth |
|--------|----------|-------------|------|
| GET | `/health` | Health check | No |
| POST | `/api/users` | Create user | No |
| POST | `/api/auth/login` | Login (returns JWT) | No |
| GET | `/api/tasks` | List user's tasks | Yes |
| POST | `/api/tasks` | Create task | Yes |
| GET | `/api/tasks/{id}` | Get task | Yes |
| PUT | `/api/tasks/{id}` | Update task | Yes |
| DELETE | `/api/tasks/{id}` | Delete task | Yes |

**Authentication:** Include `Authorization: Bearer <token>` header after login.

---

## Architectural Decisions

### Why SQLite over In-Memory Database?

- **Data persists** across application restarts (in-memory loses everything)
- **Migrations supported** for version-controlled schema evolution
- **Constraints enforced** at the database level (foreign keys, unique indexes)
- **Production parity** - easy migration path to PostgreSQL when scaling demands it

### Why JWT over Session Cookies?

- **Stateless** - no server-side session storage required
- **Horizontal scaling** - any server instance can validate tokens
- **SPA/Mobile friendly** - works natively with `Authorization` header
- **Trade-off:** no instant logout (tokens valid until 60-min expiry)

### Why REST over GraphQL/gRPC?

REST is the right fit for this simple CRUD API:
- Maps naturally to HTTP methods (GET, POST, PUT, DELETE)
- Works with any HTTP client—no special libraries needed
- Swagger provides automatic documentation
- GraphQL/gRPC add complexity without benefit for this use case

### Why Service-Layer Tests?

- **Controllers are thin** - They only extract JWT claims and delegate to services
- **Business logic lives in services** - User isolation, CRUD operations, validation
- **Fast execution** - In-memory database, no HTTP overhead

---

## Assumptions

1. **Single-user accounts** - No shared tasks or collaboration
2. **Low-medium traffic** - SQLite handles expected load
3. **60-minute sessions** - Re-login acceptable (no refresh tokens)
4. **Reverse proxy in production** - Handles TLS termination and rate limiting
5. **Simple task model** - Description and completion status only

## Trade-offs

| Decision | Benefit | Cost |
|----------|---------|------|
| SQLite | Zero infrastructure | Limited write concurrency |
| JWT (no refresh) | Stateless, simple | Re-login after 60 min |
| No pagination | Simpler API | Slow with many tasks |
| Service-layer tests | Fast, focused | No HTTP layer coverage |

## Future Improvements

- Pagination, filtering, and sorting for tasks
- Integration tests for auth flow
- Refresh tokens for longer sessions
- Rate limiting
- Structured logging
- Task due dates, priorities, and tags
- Migrate to PostgreSQL for scale
