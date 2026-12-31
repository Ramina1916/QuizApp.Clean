using QuizApp.Domain.Entities;
using QuizApp.Domain.Enums;

namespace QuizApp.Domain.UnitTests.Entities;

public class AnswerOptionTests
{
    [Fact]
    public void AddOption_ValidText_TrimsTextAndSetsCorrectness()
    {
        // Arrange
        var question = new Question(1, "Question", QuestionType.MultipleChoice, 0, 1);

        // Act
        question.AddOption("  Option text  ", false);

        // Assert
        var option = Assert.Single(question.Options);
        Assert.Equal("Option text", option.Text);
        Assert.False(option.IsCorrect);
    }

    [Fact]
    public void AddOption_NullText_ThrowsArgumentNullExceptionWithoutAddingOption()
    {
        // Arrange
        var question = new Question(1, "Question", QuestionType.MultipleChoice, 0, 1);

        // Act
        var exception = Assert.Throws<ArgumentNullException>(() => question.AddOption(null!, true));

        // Assert
        Assert.Equal("text", exception.ParamName);
        Assert.Empty(question.Options);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void AddOption_EmptyOrWhitespaceText_ThrowsArgumentExceptionWithoutAddingOption(string text)
    {
        // Arrange
        var question = new Question(1, "Question", QuestionType.MultipleChoice, 0, 1);

        // Act
        var exception = Assert.Throws<ArgumentException>(() => question.AddOption(text, true));

        // Assert
        Assert.Equal("text", exception.ParamName);
        Assert.Empty(question.Options);
    }

    [Fact]
    public void AddOption_TextExceedsMaximumLength_ThrowsArgumentExceptionWithoutAddingOption()
    {
        // Arrange
        var question = new Question(1, "Question", QuestionType.MultipleChoice, 0, 1);
        var text = new string('a', 501);

        // Act
        var exception = Assert.Throws<ArgumentException>(() => question.AddOption(text, true));

        // Assert
        Assert.Equal("text", exception.ParamName);
        Assert.Empty(question.Options);
    }

    [Fact]
    public void AddOption_TrimmedTextAtMaximumLength_AddsOptionAndPreservesCorrectness()
    {
        // Arrange
        var question = new Question(1, "Question", QuestionType.MultipleChoice, 0, 1);
        var expectedText = new string('a', 500);

        // Act
        question.AddOption($" {expectedText} ", true);

        // Assert
        var option = Assert.Single(question.Options);
        Assert.Equal(expectedText, option.Text);
        Assert.True(option.IsCorrect);
    }
}
