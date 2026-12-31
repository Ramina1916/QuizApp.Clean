using QuizApp.Presentation.Extensions;

namespace QuizApp.Presentation.UnitTests.Extensions;

public class StringExtensionsTests
{
    [Fact]
    public void ToSlug_WhenTextContainsMixedCaseAndWhitespace_ReturnsNormalizedSlug()
    {
        // Arrange
        const string text = "  Hello   World  ";

        // Act
        var result = text.ToSlug();

        // Assert
        Assert.Equal("hello-world", result);
    }

    [Fact]
    public void ToSlug_WhenTextIsNull_ReturnsEmptyString()
    {
        // Arrange
        const string? text = null;

        // Act
        var result = StringExtensions.ToSlug(text!);

        // Assert
        Assert.Equal(string.Empty, result);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" \t\r\n")]
    public void ToSlug_WhenTextIsEmptyOrWhitespace_ReturnsEmptyString(string text)
    {
        // Arrange

        // Act
        var result = text.ToSlug();

        // Assert
        Assert.Equal(string.Empty, result);
    }

    [Fact]
    public void ToSlug_WhenTextContainsSupportedPunctuation_RemovesPunctuation()
    {
        // Arrange
        const string text = "A&B?C!D,E.F;G";

        // Act
        var result = text.ToSlug();

        // Assert
        Assert.Equal("abcdefg", result);
    }

    [Fact]
    public void ToSlug_WhenPunctuationIsTheOnlyContent_ReturnsEmptyString()
    {
        // Arrange
        const string text = "&?!,.;";

        // Act
        var result = text.ToSlug();

        // Assert
        Assert.Equal(string.Empty, result);
    }

    [Fact]
    public void ToSlug_WhenTextContainsRepeatedHyphens_CollapsesAndTrimsHyphens()
    {
        // Arrange
        const string text = "---Keep---Going---";

        // Act
        var result = text.ToSlug();

        // Assert
        Assert.Equal("keep-going", result);
    }

    [Fact]
    public void ToSlug_WhenTextContainsNonWhitespaceSeparators_PreservesThem()
    {
        // Arrange
        const string text = "Rock'n:Roll";

        // Act
        var result = text.ToSlug();

        // Assert
        Assert.Equal("rock'n:roll", result);
    }

    [Fact]
    public void ToSlug_WhenTextContainsTabAndNewline_ConvertsWhitespaceRunsToHyphens()
    {
        // Arrange
        const string text = "Alpha\t\nBeta";

        // Act
        var result = text.ToSlug();

        // Assert
        Assert.Equal("alpha-beta", result);
    }
}
