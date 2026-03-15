namespace TFS.Api.Services;

public interface IAiSummaryService
{
    Task<AiSummaryResult> SummarizeAsync(string title, string? content);
}

public record AiSummaryResult(string Summary, List<string> Hashtags);
