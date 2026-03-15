using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace TFS.Api.DTOs;

public partial class ValidHashtagsAttribute : ValidationAttribute
{
    [GeneratedRegex(@"^\w+$")]
    private static partial Regex HashtagPattern();

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is not List<string> hashtags)
            return ValidationResult.Success;

        for (var i = 0; i < hashtags.Count; i++)
        {
            if (!HashtagPattern().IsMatch(hashtags[i]))
            {
                return new ValidationResult(
                    $"Hashtag '{hashtags[i]}' is invalid. Each hashtag must contain only letters, digits, or underscores (e.g. 'mytag').");
            }
        }

        return ValidationResult.Success;
    }
}
