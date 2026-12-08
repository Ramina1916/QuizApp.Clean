using System.Text.RegularExpressions;

namespace QuizApp.Presentation.Extensions;

public static class StringExtensions
{
    public static string ToSlug(this string text)
    {
        if (string.IsNullOrWhiteSpace(text)) return "";

        var slug = text.ToLowerInvariant().Trim();
        slug = Regex.Replace(slug, @"\s+", "-"); // Replace spaces with hyphens
        slug = Regex.Replace(slug, @"[&\?!\,\.\;]", ""); // Remove punctuation
        slug = Regex.Replace(slug, @"-+", "-"); // Remove multiple hyphens

        return slug.Trim('-');
    }
}