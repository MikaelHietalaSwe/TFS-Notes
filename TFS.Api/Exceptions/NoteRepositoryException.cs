namespace TFS.Api.Exceptions;

public class NoteRepositoryException : Exception
{
    public NoteRepositoryException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
