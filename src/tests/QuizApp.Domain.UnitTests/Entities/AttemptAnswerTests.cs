using QuizApp.Domain.Entities;

namespace QuizApp.Domain.UnitTests.Entities;

public class AttemptAnswerTests
{
    [Fact]
    public void Constructor_ValidValues_TrimsAndAssignsProperties()
    {
        // Arrange
        const int questionId = 7;

        // Act
        var answer = new AttemptAnswer(questionId, "  Question text  ", "  Option text  ", "  User answer  ", true, 3);

        // Assert
        Assert.Equal(questionId, answer.QuestionId);
        Assert.Equal("Question text", answer.QuestionTextSnapshot);
        Assert.Equal("Option text", answer.SelectedOptionTextSnapshot);
        Assert.Equal("User answer", answer.UserAnswer);
        Assert.True(answer.IsCorrect);
        Assert.Equal(3, answer.PointsEarned);
    }


    [Fact]
    public void Constructor_NullQuestionText_ThrowsArgumentNullException()
    {
        // Arrange, Act
        var exception = Assert.Throws<ArgumentNullException>(() =>
            new AttemptAnswer(1, null!, null, null, false, 0));

        // Assert
        Assert.Equal("questionTextSnapshot", exception.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_NonPositiveQuestionId_ThrowsArgumentOutOfRangeException(int questionId)
    {
        // Arrange, Act
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new AttemptAnswer(questionId, "Question", null, null, false, 0));

        // Assert
        Assert.Equal("questionId", exception.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyOrWhitespaceQuestionText_ThrowsArgumentException(string questionText)
    {
        // Arrange, Act
        var exception = Assert.Throws<ArgumentException>(() =>
            new AttemptAnswer(1, questionText, null, null, false, 0));

        // Assert
        Assert.Equal("questionTextSnapshot", exception.ParamName);
    }

    [Fact]
    public void Constructor_QuestionTextExceedsMaximumLength_ThrowsArgumentException()
    {
        // Arrange
        var questionText = new string('q', 1001);

        // Act
        var exception = Assert.Throws<ArgumentException>(() =>
            new AttemptAnswer(1, questionText, null, null, false, 0));

        // Assert
        Assert.Equal("questionTextSnapshot", exception.ParamName);
    }

    [Fact]
    public void Constructor_SelectedOptionExceedsMaximumLength_ThrowsArgumentException()
    {
        // Arrange
        var selectedOption = new string('o', 501);

        // Act
        var exception = Assert.Throws<ArgumentException>(() =>
            new AttemptAnswer(1, "Question", selectedOption, null, false, 0));

        // Assert
        Assert.Equal("selectedOptionTextSnapshot", exception.ParamName);
    }

    [Fact]
    public void Constructor_UserAnswerExceedsMaximumLength_ThrowsArgumentException()
    {
        // Arrange
        var userAnswer = new string('a', 2001);

        // Act
        var exception = Assert.Throws<ArgumentException>(() =>
            new AttemptAnswer(1, "Question", null, userAnswer, false, 0));

        // Assert
        Assert.Equal("userAnswer", exception.ParamName);
    }

    [Fact]
    public void Constructor_NegativePointsEarned_ThrowsArgumentOutOfRangeException()
    {
        // Arrange, Act
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new AttemptAnswer(1, "Question", null, null, true, -1));

        // Assert
        Assert.Equal("pointsEarned", exception.ParamName);
    }

    [Fact]
    public void Constructor_IncorrectAnswerWithPositivePoints_ThrowsInvalidOperationException()
    {
        // Arrange, Act
        var exception = Assert.Throws<InvalidOperationException>(() =>
            new AttemptAnswer(1, "Question", null, null, false, 1));

        // Assert
        Assert.Equal("An incorrect answer cannot earn points.", exception.Message);
    }

    [Fact]
    public void Constructor_MaximumLengthValues_AcceptsValues()
    {
        // Arrange
        var questionText = new string('q', 1000);
        var selectedOption = new string('o', 500);
        var userAnswer = new string('a', 2000);

        // Act
        var answer = new AttemptAnswer(1, questionText, selectedOption, userAnswer, true, 0);

        // Assert
        Assert.Equal(questionText, answer.QuestionTextSnapshot);
        Assert.Equal(selectedOption, answer.SelectedOptionTextSnapshot);
        Assert.Equal(userAnswer, answer.UserAnswer);
        Assert.Equal(0, answer.PointsEarned);
    }

    [Fact]
    public void Constructor_NullOptionalValuesAndIncorrectAnswerWithoutPoints_AcceptsValues()
    {
        // Arrange
        const int questionId = 2;

        // Act
        var answer = new AttemptAnswer(questionId, " Question ", null, null, false, 0);

        // Assert
        Assert.Equal(questionId, answer.QuestionId);
        Assert.Equal("Question", answer.QuestionTextSnapshot);
        Assert.Null(answer.SelectedOptionTextSnapshot);
        Assert.Null(answer.UserAnswer);
        Assert.False(answer.IsCorrect);
        Assert.Equal(0, answer.PointsEarned);
    }
}
