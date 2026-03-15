using System.ComponentModel.DataAnnotations;

namespace TFS.Api.DTOs;

public class CreateNoteDto
{
    [Required]
    [MaxLength(200)]
    public required string Title { get; set; }

    [MaxLength(10000)]
    public string? Content { get; set; }

    [MaxLength(2000)]
    public string? Summary { get; set; }

    [ValidHashtags]
    public List<string>? Hashtags { get; set; }
}
