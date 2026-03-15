using System.ComponentModel.DataAnnotations;

namespace TFS.Api.DTOs;

public class SummarizeRequestDto
{
    [Required]
    [MaxLength(200)]
    public required string Title { get; set; }

    [MaxLength(10000)]
    public string? Content { get; set; }
}
