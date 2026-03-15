using Microsoft.EntityFrameworkCore;
using TFS.Api.Data;
using TFS.Api.DTOs;
using TFS.Api.Exceptions;
using TFS.Api.Models;

namespace TFS.Api.Repositories;

public class NotesRepository : INotesRepository
{
    private readonly ApplicationDbContext _context;
    private readonly ILogger<NotesRepository> _logger;

    public NotesRepository(ApplicationDbContext context, ILogger<NotesRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<(IEnumerable<Note> Notes, int TotalCount)> GetAllByUserIdAsync(string userId, NotesQueryDto query)
    {
        try
        {
            var queryable = _context.Notes.Where(n => n.UserId == userId);

            // Search
            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var search = query.Search.ToLower();
                queryable = queryable.Where(n =>
                    n.Title.ToLower().Contains(search) ||
                    (n.Content != null && n.Content.ToLower().Contains(search)));
            }

            // Sort
            queryable = query.SortBy?.ToLowerInvariant() switch
            {
                "title" => query.SortDescending
                    ? queryable.OrderByDescending(n => n.Title)
                    : queryable.OrderBy(n => n.Title),
                "updatedat" => query.SortDescending
                    ? queryable.OrderByDescending(n => n.UpdatedAt)
                    : queryable.OrderBy(n => n.UpdatedAt),
                _ => query.SortDescending
                    ? queryable.OrderByDescending(n => n.CreatedAt)
                    : queryable.OrderBy(n => n.CreatedAt),
            };

            var totalCount = await queryable.CountAsync();

            var notes = await queryable
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize)
                .ToListAsync();

            return (notes, totalCount);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve notes for user {UserId}", userId);
            throw new NoteRepositoryException("Failed to retrieve notes.", ex);
        }
    }

    public async Task<Note?> GetByIdAsync(int id, string userId)
    {
        try
        {
            return await _context.Notes
                .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to retrieve note {NoteId} for user {UserId}", id, userId);
            throw new NoteRepositoryException($"Failed to retrieve note {id}.", ex);
        }
    }

    public async Task<Note> CreateAsync(Note note)
    {
        try
        {
            _context.Notes.Add(note);
            await _context.SaveChangesAsync();
            return note;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create note for user {UserId}", note.UserId);
            throw new NoteRepositoryException("Failed to create note.", ex);
        }
    }

    public async Task UpdateAsync(Note note)
    {
        try
        {
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to update note {NoteId}", note.Id);
            throw new NoteRepositoryException($"Failed to update note {note.Id}.", ex);
        }
    }

    public async Task<bool> DeleteAsync(int id, string userId)
    {
        try
        {
            var note = await _context.Notes
                .FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

            if (note is null)
                return false;

            _context.Notes.Remove(note);
            await _context.SaveChangesAsync();
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to delete note {NoteId} for user {UserId}", id, userId);
            throw new NoteRepositoryException($"Failed to delete note {id}.", ex);
        }
    }

    public async Task<IEnumerable<Note>> CreateRangeAsync(IEnumerable<Note> notes, string userId)
    {
        try
        {
            var noteList = notes.ToList();
            await _context.Notes.AddRangeAsync(noteList);
            await _context.SaveChangesAsync();
            return noteList;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create notes for user {UserId}", userId);
            throw new NoteRepositoryException("Failed to create notes.", ex);
        }
    }

}
