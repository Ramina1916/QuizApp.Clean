namespace YourApp.Models;

/// <summary>
/// Fixed text for one error page.
/// Fill every value with a literal in the view. Never pass an exception,
/// a model, a query string value or any user input into this record.
/// </summary>
public sealed record ErrorPageContent(
    string StatusLabel,
    string Heading,
    string Message,
    string ImageFile,
    string Theme);
