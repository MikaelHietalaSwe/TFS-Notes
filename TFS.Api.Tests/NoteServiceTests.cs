using Microsoft.Extensions.Logging;
using Moq;
using TFS.Api.DTOs;
using TFS.Api.Exceptions;
using TFS.Api.Models;
using TFS.Api.Repositories;
using TFS.Api.Services;

namespace TFS.Api.Tests;

public class NoteServiceTests
{
    private readonly Mock<INotesRepository> _repositoryMock;
    private readonly NoteService _service;
    private const string UserId = "user-123";

    public NoteServiceTests()
    {
        _repositoryMock = new Mock<INotesRepository>();
        var loggerMock = new Mock<ILogger<NoteService>>();
        _service = new NoteService(_repositoryMock.Object, loggerMock.Object);
    }

    // ----- GetAllAsync -----

    [Fact]
    public async Task GetAllAsync_Paginated_ReturnsPaginatedResponse()
    {
        var notes = new List<Note>
        {
            new() { Id = 1, Title = "Note 1", UserId = UserId, CreatedAt = DateTime.UtcNow },
            new() { Id = 2, Title = "Note 2", UserId = UserId, CreatedAt = DateTime.UtcNow }
        };
        _repositoryMock.Setup(r => r.GetAllByUserIdAsync(UserId, It.IsAny<NotesQueryDto>()))
            .ReturnsAsync((notes, 2));

        var query = new NotesQueryDto { Page = 1, PageSize = 10 };
        var result = await _service.GetAllAsync(UserId, query);

        Assert.Equal(2, result.Items.Count());
        Assert.Equal(1, result.Page);
        Assert.Equal(10, result.PageSize);
        Assert.Equal(2, result.TotalCount);
        Assert.Equal(1, result.TotalPages);
    }

    // ----- GetByIdAsync -----

    [Fact]
    public async Task GetByIdAsync_ReturnsNote_WhenExists()
    {
        var note = new Note { Id = 1, Title = "Test", Content = "Body", UserId = UserId, CreatedAt = DateTime.UtcNow };
        _repositoryMock.Setup(r => r.GetByIdAsync(1, UserId)).ReturnsAsync(note);

        var result = await _service.GetByIdAsync(1, UserId);

        Assert.Equal(1, result.Id);
        Assert.Equal("Test", result.Title);
        Assert.Equal("Body", result.Content);
    }

    [Fact]
    public async Task GetByIdAsync_ThrowsNoteNotFoundException_WhenNotFound()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(999, UserId)).ReturnsAsync((Note?)null);

        var ex = await Assert.ThrowsAsync<NoteNotFoundException>(
            () => _service.GetByIdAsync(999, UserId));

        Assert.Equal(999, ex.NoteId);
    }

    [Fact]
    public async Task GetByIdAsync_ThrowsNoteNotFoundException_WhenWrongUser()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(1, "other-user")).ReturnsAsync((Note?)null);

        await Assert.ThrowsAsync<NoteNotFoundException>(
            () => _service.GetByIdAsync(1, "other-user"));
    }

    // ----- CreateAsync -----

    [Fact]
    public async Task CreateAsync_ReturnsCreatedNote()
    {
        var dto = new CreateNoteDto { Title = "New Note", Content = "New Content" };
        _repositoryMock.Setup(r => r.CreateAsync(It.IsAny<Note>()))
            .ReturnsAsync((Note n) => { n.Id = 1; return n; });

        var result = await _service.CreateAsync(dto, UserId);

        Assert.Equal(1, result.Id);
        Assert.Equal("New Note", result.Title);
        Assert.Equal("New Content", result.Content);
        Assert.NotEqual(default, result.CreatedAt);
    }

    [Fact]
    public async Task CreateAsync_SetsCreatedAtToUtcNow()
    {
        var dto = new CreateNoteDto { Title = "Test", Content = null };
        var before = DateTime.UtcNow;
        _repositoryMock.Setup(r => r.CreateAsync(It.IsAny<Note>()))
            .ReturnsAsync((Note n) => n);

        var result = await _service.CreateAsync(dto, UserId);
        var after = DateTime.UtcNow;

        Assert.InRange(result.CreatedAt, before, after);
    }

    [Fact]
    public async Task CreateAsync_CallsRepositoryWithCorrectUserId()
    {
        var dto = new CreateNoteDto { Title = "Test", Content = "Body" };
        _repositoryMock.Setup(r => r.CreateAsync(It.IsAny<Note>()))
            .ReturnsAsync((Note n) => n);

        await _service.CreateAsync(dto, UserId);

        _repositoryMock.Verify(r => r.CreateAsync(It.Is<Note>(n => n.UserId == UserId)), Times.Once);
    }

    // ----- UpdateAsync -----

    [Fact]
    public async Task UpdateAsync_ReturnsUpdatedNote_WhenExists()
    {
        var existing = new Note { Id = 1, Title = "Old", Content = "Old", UserId = UserId, CreatedAt = DateTime.UtcNow };
        _repositoryMock.Setup(r => r.GetByIdAsync(1, UserId)).ReturnsAsync(existing);
        _repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Note>())).Returns(Task.CompletedTask);

        var dto = new UpdateNoteDto { Title = "Updated", Content = "Updated Content" };
        var result = await _service.UpdateAsync(1, dto, UserId);

        Assert.Equal("Updated", result.Title);
        Assert.Equal("Updated Content", result.Content);
        Assert.NotNull(result.UpdatedAt);
    }

    [Fact]
    public async Task UpdateAsync_ThrowsNoteNotFoundException_WhenNotFound()
    {
        _repositoryMock.Setup(r => r.GetByIdAsync(999, UserId)).ReturnsAsync((Note?)null);
        var dto = new UpdateNoteDto { Title = "X", Content = "Y" };

        var ex = await Assert.ThrowsAsync<NoteNotFoundException>(
            () => _service.UpdateAsync(999, dto, UserId));

        Assert.Equal(999, ex.NoteId);
        _repositoryMock.Verify(r => r.UpdateAsync(It.IsAny<Note>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_SetsUpdatedAtToUtcNow()
    {
        var existing = new Note { Id = 1, Title = "Old", Content = "Old", UserId = UserId, CreatedAt = DateTime.UtcNow };
        _repositoryMock.Setup(r => r.GetByIdAsync(1, UserId)).ReturnsAsync(existing);
        _repositoryMock.Setup(r => r.UpdateAsync(It.IsAny<Note>())).Returns(Task.CompletedTask);
        var before = DateTime.UtcNow;

        var dto = new UpdateNoteDto { Title = "New", Content = "New" };
        var result = await _service.UpdateAsync(1, dto, UserId);
        var after = DateTime.UtcNow;

        Assert.InRange(result.UpdatedAt!.Value, before, after);
    }

    // ----- DeleteAsync -----

    [Fact]
    public async Task DeleteAsync_Succeeds_WhenDeleted()
    {
        _repositoryMock.Setup(r => r.DeleteAsync(1, UserId)).ReturnsAsync(true);

        await _service.DeleteAsync(1, UserId);

        _repositoryMock.Verify(r => r.DeleteAsync(1, UserId), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_ThrowsNoteNotFoundException_WhenNotFound()
    {
        _repositoryMock.Setup(r => r.DeleteAsync(999, UserId)).ReturnsAsync(false);

        var ex = await Assert.ThrowsAsync<NoteNotFoundException>(
            () => _service.DeleteAsync(999, UserId));

        Assert.Equal(999, ex.NoteId);
    }

    // ----- SeedAsync -----

    [Fact]
    public async Task SeedAsync_Returns20Notes()
    {
        _repositoryMock.Setup(r => r.CreateRangeAsync(It.IsAny<IEnumerable<Note>>(), UserId))
            .ReturnsAsync((IEnumerable<Note> notes, string _) => notes.ToList());

        var result = (await _service.SeedAsync(UserId)).ToList();

        Assert.Equal(20, result.Count);
    }

    [Fact]
    public async Task SeedAsync_CallsRepositoryWithCorrectUserId()
    {
        _repositoryMock.Setup(r => r.CreateRangeAsync(It.IsAny<IEnumerable<Note>>(), UserId))
            .ReturnsAsync((IEnumerable<Note> notes, string _) => notes.ToList());

        await _service.SeedAsync(UserId);

        _repositoryMock.Verify(r => r.CreateRangeAsync(
            It.Is<List<Note>>(notes => notes.All(n => n.UserId == UserId)),
            UserId), Times.Once);
    }
}
