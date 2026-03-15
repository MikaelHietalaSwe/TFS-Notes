using TFS.Api.DTOs;
using TFS.Api.Models;

namespace TFS.Api.Repositories;

public interface INotesRepository
{
    Task<(IEnumerable<Note> Notes, int TotalCount)> GetAllByUserIdAsync(string userId, NotesQueryDto query);
    Task<Note?> GetByIdAsync(int id, string userId);
    Task<Note> CreateAsync(Note note);
    Task UpdateAsync(Note note);
    Task<bool> DeleteAsync(int id, string userId);
    Task<IEnumerable<Note>> CreateRangeAsync(IEnumerable<Note> notes, string userId);
}
