# TFS — Full-Stack Notes Application

A full-stack notes application where users can register, log in, and manage personal notes with search, sort, pagination, and AI-powered summaries. Built with ASP.NET Core 10, React 19 + TypeScript, PostgreSQL, Ollama, and Docker.

## Architecture

```
┌─────────────┐     ┌──────────────┐     ┌──────────────┐
│   Frontend   │────>│   API        │────>│  PostgreSQL   │
│  React + TS  │     │  ASP.NET 10  │     │  16-alpine    │
│  :3000       │     │  :5000       │     │  :5432        │
└─────────────┘     └──────────────┘     └──────────────┘
    Nginx proxy        JWT Auth       │    EF Core
    React Query        Identity       │    Migrations
    React Hook Form    Service Layer  │
                       Repository     │   ┌──────────────┐
                       OpenTelemetry  └──>│   Ollama      │
                                          │  llama3       │
                                          │  :11434       │
                                          └──────────────┘
                                            AI Summaries
                                            Hashtag generation
```

## Features

- **Full CRUD** — Create, read, update, and delete notes
- **Search** — Case-insensitive full-text search across title and content
- **Sort** — Sort by title, date created, or date updated (ascending/descending)
- **Pagination** — Server-side pagination with configurable page size
- **Summary & Hashtags** — Editable fields on every note, saved to the database
- **AI Summary** — Generate summaries and hashtags using Ollama (llama3), or write them manually
- **Authentication** — JWT-based registration and login with reactive auth state
- **Observability** — OpenTelemetry tracing, metrics, and log correlation
- **Health Checks** — `/health`, `/health/ready`, `/health/live` endpoints
- **Seed Data** — One-click button to populate 20 sample notes for demo purposes
- **Dockerized** — Single `docker compose up` to run everything

## Project Structure

```
TFS/
  docker-compose.yml
  TFS.Api/                    — Backend
    Controllers/              — HTTP layer (thin)
    Services/                 — Business logic + AI summary service
    Repositories/             — Data access
    Exceptions/               — Custom exception types
    Middleware/                — Global error handler
    Models/                   — EF entities
    DTOs/                     — API contracts (incl. pagination)
    Data/                     — DbContext + Migrations
  TFS.Api.Tests/              — 66 unit tests
  tfs-frontend/               — Frontend
    src/
      features/auth/          — Login, register (api, components, hooks, types)
      features/notes/         — CRUD, search, sort, pagination, AI summary
        api/                  — Consolidated notesApi object
        components/           — NotesList, CreateNoteForm, Pagination, OllamaStatus, etc.
        hooks/                — useNotes, useCreateNote, useUpdateNote, useDeleteNote, useSummarizeNote, useSeedNotes
        types/                — Note, CreateNoteRequest, UpdateNoteRequest, AiSummaryResult, etc.
      lib/                    — Axios client, React Query config
      routes/                 — Protected routing
      providers/              — AuthProvider, AppProvider
      hooks/                  — useAuth (AuthContext consumer)
      components/             — Layout, Modal
```

## Getting Started

### Prerequisites

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (includes Docker Compose)

That's it — Docker handles everything else. If you want to develop without Docker, see [Local Development](#local-development) below.

### Running with Docker (recommended)

1. Clone the repository:
   ```bash
   git clone <repository-url>
   cd TFS
   ```

2. Start all services:
   ```bash
   docker compose up --build
   ```
   On first run, the `ollama-init` container will automatically download the `llama3` model. This only happens once — the model is persisted in a Docker volume.

3. Open the app:
   - **Frontend:** http://localhost:3000
   - **API / Swagger:** http://localhost:5000/swagger
   - **Health Check:** http://localhost:5000/health

4. Register a user, log in, and start creating notes.

5. Try the AI Summary feature: click **"Generate with AI"** on a note's summary field to generate a summary and hashtags. You can also write them manually.

To stop everything:
```bash
docker compose down
```

To stop and remove all data (fresh start):
```bash
docker compose down -v
```

### Environment Variables

| Variable | Default | Description |
|---|---|---|
| `POSTGRES_PASSWORD` | `postgres` | PostgreSQL password |

Override when starting:
```bash
POSTGRES_PASSWORD=MyCustomPass123! docker compose up --build
```

## Local Development

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js 20+](https://nodejs.org/)
- [PostgreSQL 16+](https://www.postgresql.org/) (or use Docker: `docker compose up postgres`)
- [Ollama](https://ollama.ai/) (optional, for AI summaries)

### Backend (TFS.Api)

```bash
cd TFS.Api

# Restore and build
dotnet build

# Apply database migrations
dotnet ef database update

# Run the API
dotnet run
```

The API starts at `http://localhost:5000` (or the port shown in console output).

If running Ollama locally, make sure it's running on port 11434 and has the llama3 model:
```bash
ollama pull llama3
```

### Frontend (tfs-frontend)

```bash
cd tfs-frontend

# Install dependencies
npm install

# Start dev server (proxies /api to localhost:5000)
npm run dev
```

The frontend starts at `http://localhost:3000`.

The Vite dev server proxies `/api/*` requests to `http://localhost:5000`. If your API runs on a different port, update `vite.config.ts`.

### Running Tests

```bash
cd TFS.Api.Tests
dotnet test
```

66 unit tests covering controllers, services, repositories, and error handling middleware.

## API Endpoints

| Method | Route | Auth | Description |
|---|---|---|---|
| POST | `/api/auth/register` | No | Register a new user |
| POST | `/api/auth/login` | No | Login, returns JWT token |
| GET | `/api/notes` | Yes | List notes (search, sort, pagination) |
| GET | `/api/notes/{id}` | Yes | Get a single note |
| POST | `/api/notes` | Yes | Create a note |
| PUT | `/api/notes/{id}` | Yes | Update a note |
| DELETE | `/api/notes/{id}` | Yes | Delete a note |
| POST | `/api/notes/summarize` | Yes | AI summary from title + content |
| POST | `/api/notes/seed` | Yes | Populate 20 sample notes |
| GET | `/api/ollama/status` | No | Check if AI model is loaded |
| GET | `/health` | No | Overall health status |
| GET | `/health/ready` | No | Readiness (database connected) |
| GET | `/health/live` | No | Liveness (app running) |

### Search, Sort & Pagination

`GET /api/notes` accepts query parameters:

| Parameter | Type | Default | Description |
|---|---|---|---|
| `search` | string | — | Filter by title or content (case-insensitive) |
| `sortBy` | string | `createdAt` | Sort field: `title`, `createdAt`, `updatedAt` |
| `sortDescending` | bool | `true` | Sort direction |
| `page` | int | `1` | Page number |
| `pageSize` | int | `10` | Items per page (max 50) |

Example:
```
GET /api/notes?search=meeting&sortBy=title&sortDescending=false&page=1&pageSize=20
```

### AI Summary

`POST /api/notes/summarize` accepts a JSON body:

```json
{
  "title": "My Note Title",
  "content": "The full content of the note..."
}
```

Returns:
```json
{
  "summary": "A concise summary of the note.",
  "hashtags": ["#topic1", "#topic2", "#topic3"]
}
```

The summary and hashtags can then be saved to the note via the create or update endpoints — the user decides when to save.

All `/api/notes` endpoints require a JWT token in the `Authorization: Bearer <token>` header. Notes are scoped to the authenticated user.

## Tech Stack

### Backend
- **ASP.NET Core 10** — Web API with controllers
- **Entity Framework Core** — ORM with PostgreSQL (Npgsql) provider
- **ASP.NET Identity** — User management and password hashing
- **JWT Bearer** — Stateless authentication
- **OpenTelemetry** — Distributed tracing, metrics, and log correlation via OTLP
- **xUnit + Moq** — Unit testing (58 tests)

### Frontend
- **React 19** with TypeScript
- **Vite** — Build tool and dev server
- **Axios** — HTTP client with JWT interceptors
- **TanStack React Query** — Server state management with `keepPreviousData` for smooth pagination
- **React Hook Form** — Form handling with validation
- **React Router** — Client-side routing with protected routes

### AI
- **Ollama** — Local LLM inference (no API keys needed)
- **llama3** — Model for note summarization and hashtag generation

### Infrastructure
- **Docker Compose** — Orchestrates all services (PostgreSQL, API, Frontend, Ollama)
- **Nginx** — Serves the React build and proxies API requests
- **PostgreSQL 16** — Database with persistent volume

## Design Decisions

| Decision | Why |
|---|---|
| Single API project, folder separation | A notes app doesn't warrant multi-project overhead |
| JWT Bearer over cookies | Stateless, standard for SPAs talking to APIs |
| User-scoped queries at service level | Defense-in-depth — every query filters by userId |
| Repository pattern | Separates data access from business logic, enables unit testing |
| Custom exceptions over null returns | Explicit error flow, proper HTTP status codes |
| Generic error messages to client | Security — no internal details leaked |
| Server-side search with `ToLower().Contains()` | Works with both PostgreSQL and EF Core InMemory test provider |
| Server-side pagination | Avoids fetching all notes — scales with data growth |
| Ollama for AI | Runs locally in Docker, no API keys, free, and private |
| Summary & hashtags as editable fields | User controls when to save; AI fills in suggestions, not final values |
| Text-based summarize endpoint | Works for both new and existing notes without requiring a saved note ID |
| AuthProvider with React state | Token changes trigger re-renders across the app (reactive auth) |
| React Query over manual state | Handles caching, loading states, and cache invalidation |
| Feature-based folder structure | Scales well as the app grows — each feature owns its API, hooks, types |
| Consolidated notesApi object | Single import for all note API calls, better discoverability |
| Nginx reverse proxy in Docker | Single entry point, SPA routing support, no CORS needed |
| OpenTelemetry over custom logging | Industry standard, vendor-neutral observability |
