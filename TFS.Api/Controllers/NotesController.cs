using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TFS.Api.DTOs;
using TFS.Api.Models;
using TFS.Api.Services;

namespace TFS.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotesController : ControllerBase
{
    private readonly INoteService _noteService;
    private readonly IAiSummaryService _aiSummaryService;

    public NotesController(INoteService noteService, IAiSummaryService aiSummaryService)
    {
        _noteService = noteService;
        _aiSummaryService = aiSummaryService;
    }

    private string GetUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new UnauthorizedAccessException();

    [HttpGet]
    public async Task<ActionResult<PaginatedResponseDto<NoteDto>>> GetAll([FromQuery] NotesQueryDto query)
    {
        var result = await _noteService.GetAllAsync(GetUserId(), query);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<NoteDto>> GetById(int id)
    {
        var note = await _noteService.GetByIdAsync(id, GetUserId());
        return Ok(note);
    }

    [HttpPost]
    public async Task<ActionResult<NoteDto>> Create(CreateNoteDto dto)
    {
        var note = await _noteService.CreateAsync(dto, GetUserId());
        return CreatedAtAction(nameof(GetById), new { id = note.Id }, note);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<NoteDto>> Update(int id, UpdateNoteDto dto)
    {
        var note = await _noteService.UpdateAsync(id, dto, GetUserId());
        return Ok(note);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _noteService.DeleteAsync(id, GetUserId());
        return NoContent();
    }

    [HttpPost("summarize")]
    public async Task<ActionResult<AiSummaryResult>> Summarize([FromBody] SummarizeRequestDto dto)
    {
        var result = await _aiSummaryService.SummarizeAsync(dto.Title, dto.Content);
        return Ok(result);
    }

    [HttpPost("seed")]
    public async Task<ActionResult<IEnumerable<NoteDto>>> Seed()
    {
        var notes = await _noteService.SeedAsync(GetUserId());
        return Ok(notes);
    }
}
