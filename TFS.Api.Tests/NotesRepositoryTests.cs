using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Moq;
using TFS.Api.Data;
using TFS.Api.DTOs;
using TFS.Api.Models;
using TFS.Api.Repositories;

namespace TFS.Api.Tests;

public class NotesRepositoryTests : IDisposable
{
    private readonly ApplicationDbContext _context;
    private readonly NotesRepository _repository;
    private const string UserId = "user-123";
    private const string OtherUserId = "user-456";

    public NotesRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApplicationDbContext(options);
        var loggerMock = new Mock<ILogger<NotesRepository>>();
        _repository = new NotesRepository(_context, loggerMock.Object);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    private async Task<Note> SeedNoteAsync(string title = "Test", string? content = "Content", string? userId = null)
    {
        var note = new Note
        {
            Title = title,
            Content = content,
            UserId = userId ?? UserId,
            CreatedAt = DateTime.UtcNow
        };
        _context.Notes.Add(note);
        await _context.SaveChangesAsync();
        return note;
    }

    // ----- GetAllByUserIdAsync -----

    [Fact]
    public async Task GetAllByUserIdAsync_ReturnsOnlyUserNotes()
    {
        await SeedNoteAsync("My Note", userId: UserId);
        await SeedNoteAsync("Other Note", userId: OtherUserId);

        var (notes, totalCount) = await _repository.GetAllByUserIdAsync(UserId, new NotesQueryDto());

        var result = notes.ToList();
        Assert.Single(result);
        Assert.Equal("My Note", result[0].Title);
        Assert.Equal(1, totalCount);
    }

    [Fact]
    public async Task GetAllByUserIdAsync_ReturnsEmptyWhenNoNotes()
    {
        var (notes, totalCount) = await _repository.GetAllByUserIdAsync(UserId, new NotesQueryDto());

        Assert.Empty(notes);
        Assert.Equal(0, totalCount);
    }

    [Fact]
    public async Task GetAllByUserIdAsync_OrdersByCreatedAtDescending()
    {
        var older = new Note { Title = "Older", UserId = UserId, CreatedAt = DateTime.UtcNow.AddHours(-1) };
        var newer = new Note { Title = "Newer", UserId = UserId, CreatedAt = DateTime.UtcNow };
        _context.Notes.AddRange(older, newer);
        await _context.SaveChangesAsync();

        var (notes, _) = await _repository.GetAllByUserIdAsync(UserId, new NotesQueryDto());

        var result = notes.ToList();
        Assert.Equal("Newer", result[0].Title);
        Assert.Equal("Older", result[1].Title);
    }

    // ----- GetAllByUserIdAsync (with query) -----

    [Fact]
    public async Task GetAllByUserIdAsync_Query_FiltersNotesBySearchInTitle()
    {
        await SeedNoteAsync("Shopping list", content: "Buy milk");
        await SeedNoteAsync("Work tasks", content: "Finish report");

        var query = new NotesQueryDto { Search = "Shopping" };
        var (notes, totalCount) = await _repository.GetAllByUserIdAsync(UserId, query);

        Assert.Single(notes);
        Assert.Equal(1, totalCount);
        Assert.Equal("Shopping list", notes.First().Title);
    }

    [Fact]
    public async Task GetAllByUserIdAsync_Query_FiltersNotesBySearchInContent()
    {
        await SeedNoteAsync("Note A", content: "Contains important keyword");
        await SeedNoteAsync("Note B", content: "Nothing here");

        var query = new NotesQueryDto { Search = "important" };
        var (notes, totalCount) = await _repository.GetAllByUserIdAsync(UserId, query);

        Assert.Single(notes);
        Assert.Equal("Note A", notes.First().Title);
    }

    [Fact]
    public async Task GetAllByUserIdAsync_Query_SearchIsCaseInsensitive()
    {
        await SeedNoteAsync("UPPERCASE Title");

        var query = new NotesQueryDto { Search = "uppercase" };
        var (notes, totalCount) = await _repository.GetAllByUserIdAsync(UserId, query);

        Assert.Single(notes);
    }

    [Fact]
    public async Task GetAllByUserIdAsync_Query_SortsByTitleAscending()
    {
        await SeedNoteAsync("Banana");
        await SeedNoteAsync("Apple");
        await SeedNoteAsync("Cherry");

        var query = new NotesQueryDto { SortBy = "title", SortDescending = false };
        var (notes, _) = await _repository.GetAllByUserIdAsync(UserId, query);
        var list = notes.ToList();

        Assert.Equal("Apple", list[0].Title);
        Assert.Equal("Banana", list[1].Title);
        Assert.Equal("Cherry", list[2].Title);
    }

    [Fact]
    public async Task GetAllByUserIdAsync_Query_SortsByTitleDescending()
    {
        await SeedNoteAsync("Banana");
        await SeedNoteAsync("Apple");
        await SeedNoteAsync("Cherry");

        var query = new NotesQueryDto { SortBy = "title", SortDescending = true };
        var (notes, _) = await _repository.GetAllByUserIdAsync(UserId, query);
        var list = notes.ToList();

        Assert.Equal("Cherry", list[0].Title);
        Assert.Equal("Banana", list[1].Title);
        Assert.Equal("Apple", list[2].Title);
    }

    [Fact]
    public async Task GetAllByUserIdAsync_Query_ReturnsCorrectPage()
    {
        for (int i = 1; i <= 5; i++)
            await SeedNoteAsync($"Note {i}");

        var query = new NotesQueryDto { Page = 2, PageSize = 2, SortBy = "createdAt", SortDescending = false };
        var (notes, totalCount) = await _repository.GetAllByUserIdAsync(UserId, query);
        var list = notes.ToList();

        Assert.Equal(2, list.Count);
        Assert.Equal(5, totalCount);
    }

    [Fact]
    public async Task GetAllByUserIdAsync_Query_TotalCountIgnoresPagination()
    {
        for (int i = 1; i <= 10; i++)
            await SeedNoteAsync($"Note {i}");

        var query = new NotesQueryDto { Page = 1, PageSize = 3 };
        var (notes, totalCount) = await _repository.GetAllByUserIdAsync(UserId, query);

        Assert.Equal(3, notes.Count());
        Assert.Equal(10, totalCount);
    }

    [Fact]
    public async Task GetAllByUserIdAsync_Query_OnlyScopedToUser()
    {
        await SeedNoteAsync("My Note", userId: UserId);
        await SeedNoteAsync("Their Note", userId: OtherUserId);

        var query = new NotesQueryDto();
        var (notes, totalCount) = await _repository.GetAllByUserIdAsync(UserId, query);

        Assert.Single(notes);
        Assert.Equal(1, totalCount);
    }

    // ----- GetByIdAsync -----

    [Fact]
    public async Task GetByIdAsync_ReturnsNote_WhenExistsForUser()
    {
        var note = await SeedNoteAsync("Found");

        var result = await _repository.GetByIdAsync(note.Id, UserId);

        Assert.NotNull(result);
        Assert.Equal("Found", result.Title);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenNotFound()
    {
        var result = await _repository.GetByIdAsync(999, UserId);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsNull_WhenBelongsToDifferentUser()
    {
        var note = await SeedNoteAsync("Secret", userId: OtherUserId);

        var result = await _repository.GetByIdAsync(note.Id, UserId);

        Assert.Null(result);
    }

    // ----- CreateAsync -----

    [Fact]
    public async Task CreateAsync_PersistsNoteToDatabase()
    {
        var note = new Note { Title = "New", Content = "Body", UserId = UserId, CreatedAt = DateTime.UtcNow };

        var result = await _repository.CreateAsync(note);

        Assert.True(result.Id > 0);
        var fromDb = await _context.Notes.FindAsync(result.Id);
        Assert.NotNull(fromDb);
        Assert.Equal("New", fromDb.Title);
    }

    [Fact]
    public async Task CreateAsync_ReturnsNoteWithGeneratedId()
    {
        var note = new Note { Title = "Test", UserId = UserId, CreatedAt = DateTime.UtcNow };

        var result = await _repository.CreateAsync(note);

        Assert.True(result.Id > 0);
    }

    // ----- UpdateAsync -----

    [Fact]
    public async Task UpdateAsync_PersistsChangesToDatabase()
    {
        var note = await SeedNoteAsync("Original");
        note.Title = "Modified";
        note.UpdatedAt = DateTime.UtcNow;

        await _repository.UpdateAsync(note);

        var fromDb = await _context.Notes.FindAsync(note.Id);
        Assert.NotNull(fromDb);
        Assert.Equal("Modified", fromDb.Title);
        Assert.NotNull(fromDb.UpdatedAt);
    }

    // ----- DeleteAsync -----

    [Fact]
    public async Task DeleteAsync_ReturnsTrue_AndRemovesNote()
    {
        var note = await SeedNoteAsync("ToDelete");

        var result = await _repository.DeleteAsync(note.Id, UserId);

        Assert.True(result);
        Assert.Null(await _context.Notes.FindAsync(note.Id));
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenNotFound()
    {
        var result = await _repository.DeleteAsync(999, UserId);

        Assert.False(result);
    }

    [Fact]
    public async Task DeleteAsync_ReturnsFalse_WhenBelongsToDifferentUser()
    {
        var note = await SeedNoteAsync("Secret", userId: OtherUserId);

        var result = await _repository.DeleteAsync(note.Id, UserId);

        Assert.False(result);
        Assert.NotNull(await _context.Notes.FindAsync(note.Id));
    }

    // ----- CreateRangeAsync -----

    [Fact]
    public async Task CreateRangeAsync_PersistsAllNotes()
    {
        var notes = new List<Note>
        {
            new() { Title = "Note 1", UserId = UserId, CreatedAt = DateTime.UtcNow },
            new() { Title = "Note 2", UserId = UserId, CreatedAt = DateTime.UtcNow },
            new() { Title = "Note 3", UserId = UserId, CreatedAt = DateTime.UtcNow }
        };

        var result = (await _repository.CreateRangeAsync(notes, UserId)).ToList();

        Assert.Equal(3, result.Count);
        Assert.Equal(3, await _context.Notes.CountAsync());
        Assert.All(result, n => Assert.True(n.Id > 0));
    }

    [Fact]
    public async Task CreateRangeAsync_ReturnsNotesWithGeneratedIds()
    {
        var notes = new List<Note>
        {
            new() { Title = "A", UserId = UserId, CreatedAt = DateTime.UtcNow },
            new() { Title = "B", UserId = UserId, CreatedAt = DateTime.UtcNow }
        };

        var result = (await _repository.CreateRangeAsync(notes, UserId)).ToList();

        Assert.NotEqual(0, result[0].Id);
        Assert.NotEqual(0, result[1].Id);
        Assert.NotEqual(result[0].Id, result[1].Id);
    }
}
