namespace TFS.Api.Exceptions;

public class NoteNotFoundException : Exception
{
    public int NoteId { get; }

    public NoteNotFoundException(int noteId)
        : base($"Note with ID {noteId} was not found.")
    {
        NoteId = noteId;
    }
}
