using System.ComponentModel.DataAnnotations;

namespace TFS.Api.DTOs;

public record NotesQueryDto
{
    [MaxLength(200)]
    public string? Search { get; init; }
    public string SortBy { get; init; } = "createdAt";
    public bool SortDescending { get; init; } = true;
    [Range(1, int.MaxValue, ErrorMessage = "Page must be at least 1.")]
    public int Page { get; init; } = 1;

    [Range(1, 50, ErrorMessage = "PageSize must be between 1 and 50.")]
    public int PageSize { get; init; } = 10;
}
