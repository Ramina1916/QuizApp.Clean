using QuizApp.Domain.Entities;
using QuizApp.Domain.Enums;
using QuizApp.Domain.Exceptions;


namespace QuizApp.Domain.UnitTests.Entities;

public class QuestionTests
{
    [Fact]
    public void Constructor_ValidDetails_TrimsTextAndSetsProperties()
    {
        // Arrange
        const int quizId = 2;
        const int displayOrder = 3;
        const int points = 5;
        const string expectedText = "Question text";

        // Act
        var question = new Question(quizId, "  Question text  ", QuestionType.MultipleChoice, displayOrder, points);

        // Assert
        Assert.Equal(quizId, question.QuizId);
        Assert.Equal(expectedText, question.Text);
        Assert.Equal(QuestionType.MultipleChoice, question.QuestionType);
        Assert.Equal(displayOrder, question.DisplayOrder);
        Assert.Equal(points, question.Points);
        Assert.False(question.IsDeleted);
        Assert.Null(question.DeletedAt);
    }

    [Fact]
    public void Constructor_NullText_ThrowsArgumentNullException()
    {
        // Arrange, Act
        var exception = Assert.Throws<ArgumentNullException>(() =>
            new Question(1, null!, QuestionType.MultipleChoice, 0, 1));

        // Assert
        Assert.Equal("text", exception.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_NonPositiveQuizId_ThrowsArgumentOutOfRangeException(int quizId)
    {
        // Arrange, Act
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Question(quizId, "Question", QuestionType.MultipleChoice, 0, 1));

        // Assert
        Assert.Equal("quizId", exception.ParamName);
    }

    [Fact]
    public void Constructor_NegativeDisplayOrder_ThrowsArgumentOutOfRangeException()
    {
        // Arrange, Act
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new Question(1, "Question", QuestionType.MultipleChoice, -1, 1));

        // Assert
        Assert.Equal("displayOrder", exception.ParamName);
    }

    [Theory]
    [InlineData("   ", QuestionType.MultipleChoice, 1, "text")]
    [InlineData("Question", QuestionType.Unspecified, 1, "questionType")]
    [InlineData("Question", (QuestionType)99, 1, "questionType")]
    [InlineData("Question", QuestionType.MultipleChoice, 0, "points")]
    [InlineData("Question", QuestionType.MultipleChoice, 101, "points")]
    public void Constructor_InvalidQuestionDetails_ThrowsExpectedArgumentException(
        string text,
        QuestionType questionType,
        int points,
        string parameterName)
    {
        // Arrange, Act
        var exception = Record.Exception(() => new Question(1, text, questionType, 0, points));

        // Assert
        Assert.NotNull(exception);
        Assert.Equal(parameterName, ((ArgumentException)exception).ParamName);
    }

    [Fact]
    public void UpdateDetails_ValidDetails_TrimsTextAndUpdatesProperties()
    {
        // Arrange
        var question = new Question(1, "Original", QuestionType.MultipleChoice, 0, 1);

        // Act
        question.UpdateDetails("  Updated question  ", 8, QuestionType.TrueFalse);

        // Assert
        Assert.Equal("Updated question", question.Text);
        Assert.Equal(8, question.Points);
        Assert.Equal(QuestionType.TrueFalse, question.QuestionType);
    }

    [Fact]
    public void UpdateDetails_NullText_ThrowsArgumentNullException()
    {
        // Arrange
        var question = new Question(1, "Original", QuestionType.MultipleChoice, 0, 1);

        // Act
        var exception = Assert.Throws<ArgumentNullException>(() => question.UpdateDetails(null!, 2, QuestionType.TrueFalse));

        // Assert
        Assert.Equal("text", exception.ParamName);
        Assert.Equal("Original", question.Text);
    }

    [Fact]
    public void UpdateDetails_ChangesTypeWithExistingOptions_ThrowsConflictException()
    {
        // Arrange
        var question = new Question(1, "Original", QuestionType.MultipleChoice, 0, 1);
        question.AddOption("Existing option", false);

        // Act
        var exception = Assert.Throws<QuestionTypeChangeConflictException>(() =>
            question.UpdateDetails("Changed", 2, QuestionType.TrueFalse));

        // Assert
        Assert.NotNull(exception);
        Assert.Equal("Original", question.Text);
        Assert.Equal(QuestionType.MultipleChoice, question.QuestionType);
        Assert.Equal(1, question.Points);
    }

    [Theory]
    [InlineData("   ", QuestionType.MultipleChoice, 2, "text")]
    [InlineData("Updated", QuestionType.Unspecified, 2, "questionType")]
    [InlineData("Updated", (QuestionType)99, 2, "questionType")]
    [InlineData("Updated", QuestionType.TrueFalse, 0, "points")]
    [InlineData("Updated", QuestionType.TrueFalse, 101, "points")]
    public void UpdateDetails_InvalidValues_ThrowsExpectedArgumentException(
        string text,
        QuestionType questionType,
        int points,
        string parameterName)
    {
        // Arrange
        var question = new Question(1, "Original", QuestionType.MultipleChoice, 0, 1);

        // Act
        var exception = Record.Exception(() => question.UpdateDetails(text, points, questionType));

        // Assert
        Assert.NotNull(exception);
        Assert.Equal(parameterName, ((ArgumentException)exception).ParamName);
        Assert.Equal("Original", question.Text);
        Assert.Equal(QuestionType.MultipleChoice, question.QuestionType);
        Assert.Equal(1, question.Points);
    }

    [Fact]
    public void AddOption_SecondCorrectOption_ThrowsDuplicateCorrectAnswerException()
    {
        // Arrange
        var question = new Question(1, "Question", QuestionType.MultipleChoice, 0, 1);
        question.AddOption("First correct", true);

        // Act
        var exception = Assert.Throws<DuplicateCorrectAnswerException>(() => question.AddOption("Second correct", true));

        // Assert
        Assert.NotNull(exception);
        var option = Assert.Single(question.Options);
        Assert.Equal("First correct", option.Text);
        Assert.True(option.IsCorrect);
    }

    [Fact]
    public void RemoveOption_ExistingOption_RemovesIt()
    {
        // Arrange
        var question = new Question(1, "Question", QuestionType.MultipleChoice, 0, 1);
        question.AddOption("Option to remove", false);

        // Act
        question.RemoveOption(0);

        // Assert
        Assert.Empty(question.Options);
    }

    [Fact]
    public void RemoveOption_UnknownOptionId_LeavesOptionsUnchanged()
    {
        // Arrange
        var question = new Question(1, "Question", QuestionType.MultipleChoice, 0, 1);
        question.AddOption("Keep this option", false);

        // Act
        question.RemoveOption(42);

        // Assert
        var option = Assert.Single(question.Options);
        Assert.Equal("Keep this option", option.Text);
    }

    [Fact]
    public void Delete_ActiveQuestion_SoftDeletesAndIsIdempotent()
    {
        // Arrange
        var question = new Question(1, "Question", QuestionType.MultipleChoice, 0, 1);
        var beforeDelete = DateTime.UtcNow;

        // Act
        question.Delete();
        var deletedAtAfterFirstCall = question.DeletedAt;
        question.Delete();
        var afterSecondCall = DateTime.UtcNow;

        // Assert
        Assert.True(question.IsDeleted);
        Assert.NotNull(deletedAtAfterFirstCall);
        Assert.InRange(deletedAtAfterFirstCall.Value, beforeDelete, afterSecondCall);
        Assert.Equal(deletedAtAfterFirstCall, question.DeletedAt);
    }


    [Fact]
    public void ClearOptions_OptionsExist_RemovesAllOptions()
    {
        // Arrange
        var question = new Question(1, "Question", QuestionType.MultipleChoice, 0, 1);
        question.AddOption("First option", false);
        question.AddOption("Second option", false);

        // Act
        question.ClearOptions();

        // Assert
        Assert.Empty(question.Options);
    }

}
