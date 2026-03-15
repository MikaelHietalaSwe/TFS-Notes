using TFS.Api.DTOs;
using TFS.Api.Exceptions;
using TFS.Api.Models;
using TFS.Api.Repositories;

namespace TFS.Api.Services;

public class NoteService(INotesRepository repository, ILogger<NoteService> logger) : INoteService
{
    public async Task<PaginatedResponseDto<NoteDto>> GetAllAsync(string userId, NotesQueryDto query)
    {
        logger.LogInformation("Retrieving notes for user {UserId} (search={Search}, sortBy={SortBy}, page={Page})",
            userId, query.Search, query.SortBy, query.Page);

        var (notes, totalCount) = await repository.GetAllByUserIdAsync(userId, query);

        return new PaginatedResponseDto<NoteDto>
        {
            Items = notes.Select(MapToDto),
            Page = query.Page,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<NoteDto> GetByIdAsync(int id, string userId)
    {
        logger.LogInformation("Retrieving note {NoteId} for user {UserId}", id, userId);
        var note = await repository.GetByIdAsync(id, userId);

        if (note is null)
        {
            logger.LogWarning("Note {NoteId} not found for user {UserId}", id, userId);
            throw new NoteNotFoundException(id);
        }

        return MapToDto(note);
    }

    public async Task<NoteDto> CreateAsync(CreateNoteDto dto, string userId)
    {
        logger.LogInformation("Creating note for user {UserId}", userId);

        var note = new Note
        {
            Title = dto.Title,
            Content = dto.Content,
            Summary = dto.Summary,
            Hashtags = StripHashes(dto.Hashtags),
            UserId = userId,
            CreatedAt = DateTime.UtcNow
        };

        await repository.CreateAsync(note);
        logger.LogInformation("Created note {NoteId} for user {UserId}", note.Id, userId);
        return MapToDto(note);
    }

    public async Task<NoteDto> UpdateAsync(int id, UpdateNoteDto dto, string userId)
    {
        logger.LogInformation("Updating note {NoteId} for user {UserId}", id, userId);
        var note = await repository.GetByIdAsync(id, userId);

        if (note is null)
        {
            logger.LogWarning("Note {NoteId} not found for user {UserId}", id, userId);
            throw new NoteNotFoundException(id);
        }

        note.Title = dto.Title;
        note.Content = dto.Content;
        note.Summary = dto.Summary;
        note.Hashtags = StripHashes(dto.Hashtags);
        note.UpdatedAt = DateTime.UtcNow;

        await repository.UpdateAsync(note);
        logger.LogInformation("Updated note {NoteId} for user {UserId}", id, userId);
        return MapToDto(note);
    }

    public async Task DeleteAsync(int id, string userId)
    {
        logger.LogInformation("Deleting note {NoteId} for user {UserId}", id, userId);
        var deleted = await repository.DeleteAsync(id, userId);

        if (!deleted)
        {
            logger.LogWarning("Note {NoteId} not found for user {UserId}", id, userId);
            throw new NoteNotFoundException(id);
        }

        logger.LogInformation("Deleted note {NoteId} for user {UserId}", id, userId);
    }

    private static List<string> StripHashes(List<string>? hashtags) =>
        hashtags?.Select(t => t.TrimStart('#')).Where(t => t.Length > 0).ToList() ?? [];

    private static NoteDto MapToDto(Note note)
    {
        return new NoteDto
        {
            Id = note.Id,
            Title = note.Title,
            Content = note.Content,
            CreatedAt = note.CreatedAt,
            UpdatedAt = note.UpdatedAt,
            Summary = note.Summary,
            Hashtags = note.Hashtags
        };
    }

    public async Task<IEnumerable<NoteDto>> SeedAsync(string userId)
    {
     
         var notes = GetSeedNotes(userId);

          var createdNotes = await repository.CreateRangeAsync(notes, userId);
          return createdNotes.Select(MapToDto);
    }

     private static List<Note> GetSeedNotes(string userId)
    {
        var baseDate = DateTime.UtcNow.AddDays(-30);
        return
        [
            new() { Title = "Weekly Team Standup Notes", Content = "Discussed sprint progress. Backend API is ahead of schedule. Frontend needs help with pagination component. Action items: Sarah to review PR #42, Mike to set up staging environment by Friday.", UserId = userId, CreatedAt = baseDate },
            new() { Title = "Docker Compose Best Practices", Content = "Always use healthchecks for dependent services. Pin image versions in production. Use named volumes for persistent data. Keep .env files out of version control. Consider multi-stage builds to reduce image size.", UserId = userId, CreatedAt = baseDate.AddDays(1) },
            new() { Title = "PostgreSQL vs SQL Server", Content = "PostgreSQL: open source, runs on Linux/Docker easily, great JSON support, extensible with plugins. SQL Server: better tooling on Windows, SSMS is powerful, licensing costs. For this project we chose PostgreSQL for Docker compatibility.", UserId = userId, CreatedAt = baseDate.AddDays(2) },
            new() { Title = "JWT Authentication Flow", Content = "1. User registers with email/password. 2. User logs in, server validates credentials. 3. Server generates JWT with user claims. 4. Client stores token and sends it in Authorization header. 5. Server validates token on each request. Token expires after 24 hours.", UserId = userId, CreatedAt = baseDate.AddDays(3) },
            new() { Title = "React Query Caching Strategy", Content = "Use staleTime to control when data is considered stale. Set gcTime for garbage collection of unused queries. Use queryKey arrays for automatic cache invalidation. keepPreviousData prevents loading flashes during pagination.", UserId = userId, CreatedAt = baseDate.AddDays(4) },
            new() { Title = "Grocery List", Content = "Milk, eggs, bread, chicken breast, broccoli, rice, olive oil, garlic, onions, tomatoes, pasta, parmesan cheese, bananas, coffee beans, dark chocolate.", UserId = userId, CreatedAt = baseDate.AddDays(5) },
            new() { Title = "Book Recommendations", Content = "Clean Code by Robert Martin — essential for any developer. Designing Data-Intensive Applications by Martin Kleppmann — deep dive into distributed systems. The Pragmatic Programmer by Hunt & Thomas — timeless advice on software craftsmanship.", UserId = userId, CreatedAt = baseDate.AddDays(6) },
            new() { Title = "OpenTelemetry Setup Guide", Content = "Add OpenTelemetry NuGet packages. Configure tracing for ASP.NET Core, HttpClient, and database. Configure metrics for request duration and throughput. Export via OTLP to Jaeger, Grafana, or any compatible backend. Use correlation IDs for end-to-end tracing.", UserId = userId, CreatedAt = baseDate.AddDays(7) },
            new() { Title = "API Design Principles", Content = "Use RESTful conventions: GET for reads, POST for creates, PUT for updates, DELETE for deletes. Return proper HTTP status codes. Paginate list endpoints. Version your API. Validate input at the boundary. Never expose internal IDs or stack traces.", UserId = userId, CreatedAt = baseDate.AddDays(8) },
            new() { Title = "Meeting: Q1 Planning", Content = "Goals for Q1: Launch notes service v1.0, integrate AI summarization, set up CI/CD pipeline, achieve 80% test coverage. Budget approved for AWS hosting. Team growing by 2 developers in February.", UserId = userId, CreatedAt = baseDate.AddDays(9) },
            new() { Title = "Git Workflow Cheat Sheet", Content = "Feature branches from main. Commit messages: type(scope): description. Squash merge to main. Tag releases with semver. Never force push to main. Use PR reviews for all changes. Rebase feature branches to keep history clean.", UserId = userId, CreatedAt = baseDate.AddDays(10) },
            new() { Title = "Debugging Production Issues", Content = "Step 1: Check logs and metrics dashboards. Step 2: Reproduce locally if possible. Step 3: Identify the root cause, not just symptoms. Step 4: Write a failing test. Step 5: Fix and verify. Step 6: Add monitoring to prevent recurrence.", UserId = userId, CreatedAt = baseDate.AddDays(11) },
            new() { Title = "Workout Plan - March", Content = "Monday: Chest + Triceps. Tuesday: Back + Biceps. Wednesday: Rest or light cardio. Thursday: Legs + Shoulders. Friday: Full body compound lifts. Weekend: Active recovery, walking, stretching. Goal: increase squat to 100kg.", UserId = userId, CreatedAt = baseDate.AddDays(12) },
            new() { Title = "Entity Framework Core Tips", Content = "Use AsNoTracking for read-only queries. Avoid N+1 by using Include for eager loading. Use migrations for schema changes. Index frequently queried columns. Use projection (Select) to avoid loading unnecessary data.", UserId = userId, CreatedAt = baseDate.AddDays(13) },
            new() { Title = "Travel Plans - Summer 2026", Content = "Option A: Road trip through Norway — fjords, hiking, northern lights. Option B: Japan — Tokyo, Kyoto, Osaka food tour. Option C: Portugal — Lisbon, Porto, Algarve beaches. Budget: ~2000 EUR per person for 10 days.", UserId = userId, CreatedAt = baseDate.AddDays(14) },
            new() { Title = "CI/CD Pipeline Design", Content = "Trigger on push to main and PR branches. Steps: restore, build, test, lint, security scan, Docker build, push to registry, deploy to staging. Manual approval for production. Use caching for NuGet and npm packages.", UserId = userId, CreatedAt = baseDate.AddDays(15) },
            new() { Title = "Recipe: Pasta Carbonara", Content = "Ingredients: 400g spaghetti, 200g guanciale, 4 egg yolks, 100g pecorino romano, black pepper. Cook pasta al dente. Fry guanciale until crispy. Mix yolks with cheese. Toss hot pasta with guanciale, then egg mixture off heat. Serve immediately.", UserId = userId, CreatedAt = baseDate.AddDays(16) },
            new() { Title = "Kubernetes vs Docker Compose", Content = "Docker Compose: simple, great for development and small deployments. Kubernetes: complex but handles scaling, self-healing, rolling updates. For a notes app, Docker Compose is more than enough. Kubernetes makes sense at scale with multiple services and teams.", UserId = userId, CreatedAt = baseDate.AddDays(17) },
            new() { Title = "Code Review Checklist", Content = "Does the code do what the PR description says? Are there tests? Is error handling appropriate? Are there security concerns (injection, auth)? Is the code readable? Are there performance issues? Does it follow project conventions?", UserId = userId, CreatedAt = baseDate.AddDays(18) },
            new() { Title = "Ideas for Side Projects", Content = "1. Personal finance tracker with charts. 2. Recipe app with ingredient scaling. 3. Habit tracker with streaks. 4. Markdown blog engine. 5. Weather dashboard with historical data. Pick one and ship it in a weekend!", UserId = userId, CreatedAt = baseDate.AddDays(19) },
        ];
    }

}
