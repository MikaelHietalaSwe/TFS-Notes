using TFS.Api.DTOs;

namespace TFS.Api.Services;

public interface INoteService
{
    Task<PaginatedResponseDto<NoteDto>> GetAllAsync(string userId, NotesQueryDto query);
    Task<NoteDto> GetByIdAsync(int id, string userId);
    Task<NoteDto> CreateAsync(CreateNoteDto dto, string userId);
    Task<NoteDto> UpdateAsync(int id, UpdateNoteDto dto, string userId);
    Task DeleteAsync(int id, string userId);
    Task<IEnumerable<NoteDto>> SeedAsync(string userId);
}
