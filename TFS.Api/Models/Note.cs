namespace TFS.Api.Models;

public class Note
{
    public int Id { get; set; }

    public required string Title { get; set; }

    public string? Content { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public string? Summary { get; set; }

    public List<string> Hashtags { get; set; } = [];

    public required string UserId { get; set; }

    public ApplicationUser User { get; set; } = null!;
}
