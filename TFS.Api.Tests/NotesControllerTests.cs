using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using TFS.Api.Controllers;
using TFS.Api.DTOs;
using TFS.Api.Exceptions;
using TFS.Api.Services;

namespace TFS.Api.Tests;

public class NotesControllerTests
{
    private readonly Mock<INoteService> _serviceMock;
    private readonly Mock<IAiSummaryService> _aiSummaryMock;
    private readonly NotesController _controller;
    private const string UserId = "user-123";

    public NotesControllerTests()
    {
        _serviceMock = new Mock<INoteService>();
        _aiSummaryMock = new Mock<IAiSummaryService>();
        _controller = new NotesController(_serviceMock.Object, _aiSummaryMock.Object);

        // Set up ClaimsPrincipal so GetUserId() works
        var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, UserId) };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext { User = new ClaimsPrincipal(identity) }
        };
    }

    // ----- GetAll -----

    [Fact]
    public async Task GetAll_ReturnsOk_WithPaginatedNotes()
    {
        var response = new PaginatedResponseDto<NoteDto>
        {
            Items = new List<NoteDto>
            {
                new() { Id = 1, Title = "Note 1" },
                new() { Id = 2, Title = "Note 2" }
            },
            Page = 1,
            PageSize = 10,
            TotalCount = 2
        };
        _serviceMock.Setup(s => s.GetAllAsync(UserId, It.IsAny<NotesQueryDto>())).ReturnsAsync(response);

        var result = await _controller.GetAll(new NotesQueryDto());

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returned = Assert.IsType<PaginatedResponseDto<NoteDto>>(okResult.Value);
        Assert.Equal(2, returned.Items.Count());
        Assert.Equal(1, returned.Page);
        Assert.Equal(2, returned.TotalCount);
    }

    // ----- GetById -----

    [Fact]
    public async Task GetById_ReturnsOk_WhenFound()
    {
        var note = new NoteDto { Id = 1, Title = "Test" };
        _serviceMock.Setup(s => s.GetByIdAsync(1, UserId)).ReturnsAsync(note);

        var result = await _controller.GetById(1);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returned = Assert.IsType<NoteDto>(okResult.Value);
        Assert.Equal("Test", returned.Title);
    }

    [Fact]
    public async Task GetById_ThrowsNoteNotFoundException_WhenNotFound()
    {
        _serviceMock.Setup(s => s.GetByIdAsync(999, UserId))
            .ThrowsAsync(new NoteNotFoundException(999));

        await Assert.ThrowsAsync<NoteNotFoundException>(() => _controller.GetById(999));
    }

    // ----- Create -----

    [Fact]
    public async Task Create_Returns201_WithCreatedNote()
    {
        var dto = new CreateNoteDto { Title = "New", Content = "Body" };
        var created = new NoteDto { Id = 1, Title = "New", Content = "Body", CreatedAt = DateTime.UtcNow };
        _serviceMock.Setup(s => s.CreateAsync(dto, UserId)).ReturnsAsync(created);

        var result = await _controller.Create(dto);

        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(201, createdResult.StatusCode);
        var returned = Assert.IsType<NoteDto>(createdResult.Value);
        Assert.Equal("New", returned.Title);
    }

    // ----- Update -----

    [Fact]
    public async Task Update_ReturnsOk_WhenFound()
    {
        var dto = new UpdateNoteDto { Title = "Updated", Content = "Updated" };
        var updated = new NoteDto { Id = 1, Title = "Updated", Content = "Updated", UpdatedAt = DateTime.UtcNow };
        _serviceMock.Setup(s => s.UpdateAsync(1, dto, UserId)).ReturnsAsync(updated);

        var result = await _controller.Update(1, dto);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returned = Assert.IsType<NoteDto>(okResult.Value);
        Assert.Equal("Updated", returned.Title);
    }

    [Fact]
    public async Task Update_ThrowsNoteNotFoundException_WhenNotFound()
    {
        var dto = new UpdateNoteDto { Title = "X", Content = "Y" };
        _serviceMock.Setup(s => s.UpdateAsync(999, dto, UserId))
            .ThrowsAsync(new NoteNotFoundException(999));

        await Assert.ThrowsAsync<NoteNotFoundException>(() => _controller.Update(999, dto));
    }

    // ----- Delete -----

    [Fact]
    public async Task Delete_Returns204_WhenDeleted()
    {
        _serviceMock.Setup(s => s.DeleteAsync(1, UserId)).Returns(Task.CompletedTask);

        var result = await _controller.Delete(1);

        Assert.IsType<NoContentResult>(result);
    }

    [Fact]
    public async Task Delete_ThrowsNoteNotFoundException_WhenNotFound()
    {
        _serviceMock.Setup(s => s.DeleteAsync(999, UserId))
            .ThrowsAsync(new NoteNotFoundException(999));

        await Assert.ThrowsAsync<NoteNotFoundException>(() => _controller.Delete(999));
    }

    // ----- Summarize -----

    [Fact]
    public async Task Summarize_ReturnsOk_WithSummary()
    {
        var dto = new SummarizeRequestDto { Title = "Test", Content = "Some content" };
        _aiSummaryMock.Setup(a => a.SummarizeAsync("Test", "Some content"))
            .ReturnsAsync(new AiSummaryResult("A summary.", new List<string> { "test" }));

        var result = await _controller.Summarize(dto);

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returned = Assert.IsType<AiSummaryResult>(okResult.Value);
        Assert.Equal("A summary.", returned.Summary);
        Assert.Single(returned.Hashtags);
    }

    [Fact]
    public async Task Summarize_ThrowsHttpRequestException_WhenAiUnavailable()
    {
        var dto = new SummarizeRequestDto { Title = "Test", Content = "Content" };
        _aiSummaryMock.Setup(a => a.SummarizeAsync("Test", "Content"))
            .ThrowsAsync(new HttpRequestException("Connection refused"));

        await Assert.ThrowsAsync<HttpRequestException>(() => _controller.Summarize(dto));
    }

    // ----- Seed -----

    [Fact]
    public async Task Seed_ReturnsOk_WithSeededNotes()
    {
        var seeded = new List<NoteDto>
        {
            new() { Id = 1, Title = "Note 1" },
            new() { Id = 2, Title = "Note 2" }
        };
        _serviceMock.Setup(s => s.SeedAsync(UserId)).ReturnsAsync(seeded);

        var result = await _controller.Seed();

        var okResult = Assert.IsType<OkObjectResult>(result.Result);
        var returned = Assert.IsAssignableFrom<IEnumerable<NoteDto>>(okResult.Value);
        Assert.Equal(2, returned.Count());
    }
}
