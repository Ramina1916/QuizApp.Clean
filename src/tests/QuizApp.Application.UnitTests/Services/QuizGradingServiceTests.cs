using QuizApp.Application.DTOs.Attempt;
using QuizApp.Application.Services;
using QuizApp.Domain.Entities;
using QuizApp.Domain.Enums;

namespace QuizApp.Application.UnitTests.Services;

public class QuizGradingServiceTests
{
    [Fact]
    public void Grade_ShortAnswerMatchesIgnoringCaseAndWhitespace_ReturnsEarnedPoints()
    {
        // Arrange
        var quiz = new Quiz("Test quiz", null, "General", DifficultyLevel.Easy, 10, "user");
        var question = new Question(1, "Capital?", QuestionType.ShortAnswer, 0, 5);
        question.AddOption(" Paris ", true);
        quiz.Questions.Add(question);
        var submissions = new List<SubmittedAnswerDto>
        {
            new(question.Id, null, "  PARIS  ")
        };
        var service = new QuizGradingService();

        // Act
        var result = service.Grade(quiz, submissions);

        // Assert
        Assert.Equal(5, result.EarnedScore);
        Assert.Equal(5, result.MaxScore);
        var gradedAnswer = Assert.Single(result.GradedAnswers);
        Assert.True(gradedAnswer.IsCorrect);
        Assert.Equal(5, gradedAnswer.PointsEarned);
        Assert.Equal("  PARIS  ", gradedAnswer.SelectedOptionTextSnapshot);
    }

    [Fact]
    public void Grade_NullQuiz_ThrowsArgumentNullException()
    {
        // Arrange
        var service = new QuizGradingService();
        var submissions = new List<SubmittedAnswerDto>();

        // Act
        var exception = Assert.Throws<ArgumentNullException>(() => service.Grade(null!, submissions));

        // Assert
        Assert.Equal("quiz", exception.ParamName);
    }

    [Fact]
    public void Grade_NullSubmissions_ThrowsArgumentNullException()
    {
        // Arrange
        var service = new QuizGradingService();
        var quiz = new Quiz("Test quiz", null, "General", DifficultyLevel.Easy, 10, "user");

        // Act
        var exception = Assert.Throws<ArgumentNullException>(() => service.Grade(quiz, null!));

        // Assert
        Assert.Equal("submissions", exception.ParamName);
    }

    [Fact]
    public void Grade_EmptySubmissions_ReturnsMaximumScoreAndNoGradedAnswers()
    {
        // Arrange
        var quiz = new Quiz("Test quiz", null, "General", DifficultyLevel.Easy, 10, "user");
        quiz.Questions.Add(new Question(1, "Capital?", QuestionType.ShortAnswer, 0, 5));
        var service = new QuizGradingService();

        // Act
        var result = service.Grade(quiz, []);

        // Assert
        Assert.Equal(0, result.EarnedScore);
        Assert.Equal(5, result.MaxScore);
        Assert.Empty(result.GradedAnswers);
    }

    [Fact]
    public void Grade_UnknownQuestionId_SkipsSubmission()
    {
        // Arrange
        var quiz = new Quiz("Test quiz", null, "General", DifficultyLevel.Easy, 10, "user");
        var question = new Question(1, "Capital?", QuestionType.ShortAnswer, 0, 5);
        question.AddOption("Paris", true);
        quiz.Questions.Add(question);
        var submissions = new List<SubmittedAnswerDto>
        {
            new(99, null, "Paris")
        };
        var service = new QuizGradingService();

        // Act
        var result = service.Grade(quiz, submissions);

        // Assert
        Assert.Equal(0, result.EarnedScore);
        Assert.Equal(5, result.MaxScore);
        Assert.Empty(result.GradedAnswers);
    }

    [Fact]
    public void Grade_ShortAnswerDoesNotMatch_ReturnsZeroPointsAndOriginalAnswerSnapshot()
    {
        // Arrange
        var quiz = new Quiz("Test quiz", null, "General", DifficultyLevel.Easy, 10, "user");
        var question = new Question(1, "Capital?", QuestionType.ShortAnswer, 0, 5);
        question.AddOption("Paris", true);
        quiz.Questions.Add(question);
        var submissions = new List<SubmittedAnswerDto>
        {
            new(question.Id, null, "London")
        };
        var service = new QuizGradingService();

        // Act
        var result = service.Grade(quiz, submissions);

        // Assert
        Assert.Equal(0, result.EarnedScore);
        var gradedAnswer = Assert.Single(result.GradedAnswers);
        Assert.False(gradedAnswer.IsCorrect);
        Assert.Equal(0, gradedAnswer.PointsEarned);
        Assert.Equal("London", gradedAnswer.SelectedOptionTextSnapshot);
        Assert.Equal("London", gradedAnswer.UserAnswer);
    }

    [Fact]
    public void Grade_ShortAnswerIsNull_ReturnsIncorrectAnswerWithNullSnapshot()
    {
        // Arrange
        var quiz = new Quiz("Test quiz", null, "General", DifficultyLevel.Easy, 10, "user");
        var question = new Question(1, "Capital?", QuestionType.ShortAnswer, 0, 5);
        question.AddOption("Paris", true);
        quiz.Questions.Add(question);
        var submissions = new List<SubmittedAnswerDto>
        {
            new(question.Id, null, null)
        };
        var service = new QuizGradingService();

        // Act
        var result = service.Grade(quiz, submissions);

        // Assert
        Assert.Equal(0, result.EarnedScore);
        var gradedAnswer = Assert.Single(result.GradedAnswers);
        Assert.False(gradedAnswer.IsCorrect);
        Assert.Null(gradedAnswer.SelectedOptionTextSnapshot);
        Assert.Null(gradedAnswer.UserAnswer);
    }

    [Fact]
    public void Grade_CorrectSelectedOption_ReturnsOptionTextAndPoints()
    {
        // Arrange
        var quiz = new Quiz("Test quiz", null, "General", DifficultyLevel.Easy, 10, "user");
        var question = new Question(1, "Two plus two?", QuestionType.MultipleChoice, 0, 7);
        question.AddOption("4", true);
        quiz.Questions.Add(question);
        var submissions = new List<SubmittedAnswerDto>
        {
            new(question.Id, 0, null),
            new(question.Id, 99, "not selected")
        };
        var service = new QuizGradingService();

        // Act
        var result = service.Grade(quiz, submissions);

        // Assert
        Assert.Equal(7, result.EarnedScore);
        Assert.Equal(7, result.MaxScore);
        Assert.Collection(
            result.GradedAnswers,
            gradedAnswer =>
            {
                Assert.True(gradedAnswer.IsCorrect);
                Assert.Equal(7, gradedAnswer.PointsEarned);
                Assert.Equal("4", gradedAnswer.SelectedOptionTextSnapshot);
                Assert.Null(gradedAnswer.UserAnswer);
            },
            gradedAnswer =>
            {
                Assert.False(gradedAnswer.IsCorrect);
                Assert.Equal(0, gradedAnswer.PointsEarned);
                Assert.Null(gradedAnswer.SelectedOptionTextSnapshot);
                Assert.Equal("not selected", gradedAnswer.UserAnswer);
            });
    }

    [Fact]
    public void Grade_SelectedIncorrectOption_ReturnsZeroPointsAndOptionText()
    {
        // Arrange
        var quiz = new Quiz("Test quiz", null, "General", DifficultyLevel.Easy, 10, "user");
        var question = new Question(1, "Two plus two?", QuestionType.TrueFalse, 0, 3);
        question.AddOption("False", false);
        quiz.Questions.Add(question);
        var submissions = new List<SubmittedAnswerDto>
        {
            new(question.Id, 0, "False")
        };
        var service = new QuizGradingService();

        // Act
        var result = service.Grade(quiz, submissions);

        // Assert
        Assert.Equal(0, result.EarnedScore);
        var gradedAnswer = Assert.Single(result.GradedAnswers);
        Assert.False(gradedAnswer.IsCorrect);
        Assert.Equal(0, gradedAnswer.PointsEarned);
        Assert.Equal("False", gradedAnswer.SelectedOptionTextSnapshot);
        Assert.Equal("False", gradedAnswer.UserAnswer);
    }
}
