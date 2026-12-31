using QuizApp.Domain.Entities;
using QuizApp.Domain.Exceptions;

namespace QuizApp.Domain.UnitTests.Entities;

public class QuizAttemptTests
{
    [Fact]
    public void Constructor_ValidValues_CreatesAttemptWithTrimmedUserId()
    {
        // Arrange
        var startedAt = new DateTime(2030, 1, 1, 12, 0, 0, DateTimeKind.Utc);
        var expiresAt = startedAt.AddHours(1);

        // Act
        var attempt = new QuizAttempt(7, "  user-id  ", startedAt, expiresAt, 10);

        // Assert
        Assert.Equal(7, attempt.QuizId);
        Assert.Equal("user-id", attempt.UserId);
    }


    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_NonPositiveQuizId_ThrowsArgumentOutOfRangeException(int quizId)
    {
        // Arrange
        var startedAt = new DateTime(2030, 1, 1, 12, 0, 0, DateTimeKind.Utc);

        // Act
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new QuizAttempt(quizId, "user-id", startedAt, startedAt.AddHours(1), 10));

        // Assert
        Assert.Equal("quizId", exception.ParamName);
    }

    [Fact]
    public void Constructor_NullUserId_ThrowsArgumentNullException()
    {
        // Arrange
        var startedAt = new DateTime(2030, 1, 1, 12, 0, 0, DateTimeKind.Utc);

        // Act
        var exception = Assert.Throws<ArgumentNullException>(() =>
            new QuizAttempt(7, null!, startedAt, startedAt.AddHours(1), 10));

        // Assert
        Assert.Equal("userId", exception.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WhitespaceUserId_ThrowsArgumentException(string userId)
    {
        // Arrange
        var startedAt = new DateTime(2030, 1, 1, 12, 0, 0, DateTimeKind.Utc);

        // Act
        var exception = Assert.Throws<ArgumentException>(() =>
            new QuizAttempt(7, userId, startedAt, startedAt.AddHours(1), 10));

        // Assert
        Assert.Equal("userId", exception.ParamName);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Constructor_ExpirationNotAfterStart_ThrowsArgumentException(bool sameTime)
    {
        // Arrange
        var startedAt = new DateTime(2030, 1, 1, 12, 0, 0, DateTimeKind.Utc);
        var expiresAt = sameTime ? startedAt : startedAt.AddTicks(-1);

        // Act
        var exception = Assert.Throws<ArgumentException>(() =>
            new QuizAttempt(7, "user-id", startedAt, expiresAt, 10));

        // Assert
        Assert.Equal("expiresAt", exception.ParamName);
    }

    [Fact]
    public void Constructor_NegativeMaximumScore_ThrowsArgumentOutOfRangeException()
    {
        // Arrange
        var startedAt = new DateTime(2030, 1, 1, 12, 0, 0, DateTimeKind.Utc);

        // Act
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            new QuizAttempt(7, "user-id", startedAt, startedAt.AddHours(1), -1));

        // Assert
        Assert.Equal("maxScore", exception.ParamName);
    }

    [Fact]
    public void Constructor_ZeroMaximumScore_CreatesAttempt()
    {
        // Arrange
        var startedAt = new DateTime(2030, 1, 1, 12, 0, 0, DateTimeKind.Utc);
        var expiresAt = startedAt.AddHours(1);

        // Act
        var attempt = new QuizAttempt(7, "user-id", startedAt, expiresAt, 0);

        // Assert
        Assert.Equal(0, attempt.MaxScore);
        Assert.False(attempt.IsCompleted);
    }

    [Fact]
    public void IsCompleted_NewAttempt_ReturnsFalse()
    {
        // Arrange
        var attempt = CreateAttempt();

        // Act
        var isCompleted = attempt.IsCompleted;

        // Assert
        Assert.False(isCompleted);
    }

    [Fact]
    public void Expire_BeforeExpiration_ThrowsAttemptNotExpiredExceptionWithoutCompleting()
    {
        // Arrange
        var attempt = CreateAttempt();
        var beforeExpiration = attempt.ExpiresAt.AddTicks(-1);

        // Act
        Assert.Throws<AttemptNotExpiredException>(() => attempt.Expire(beforeExpiration));

        // Assert
        Assert.False(attempt.IsCompleted);
        Assert.Null(attempt.CompletedAt);
    }

    [Fact]
    public void Expire_AtExpiration_CompletesAttemptAtProvidedTime()
    {
        // Arrange
        var attempt = CreateAttempt();
        var expirationTime = attempt.ExpiresAt;

        // Act
        attempt.Expire(expirationTime);

        // Assert
        Assert.True(attempt.IsCompleted);
        Assert.Equal(expirationTime, attempt.CompletedAt);
    }

    [Fact]
    public void Expire_AlreadyCompleted_DoesNotChangeCompletionTime()
    {
        // Arrange
        var attempt = CreateAttempt();
        var firstCompletionTime = attempt.ExpiresAt;
        attempt.Expire(firstCompletionTime);
        var laterTime = firstCompletionTime.AddMinutes(1);

        // Act
        attempt.Expire(laterTime);

        // Assert
        Assert.Equal(firstCompletionTime, attempt.CompletedAt);
    }

    [Fact]
    public void Complete_NullAnswers_ThrowsArgumentNullExceptionWithoutCompleting()
    {
        // Arrange
        var attempt = CreateAttempt();

        // Act
        var exception = Assert.Throws<ArgumentNullException>(() => attempt.Complete(5, null!));

        // Assert
        Assert.Equal("answers", exception.ParamName);
        Assert.False(attempt.IsCompleted);
        Assert.Empty(attempt.Answers);
    }

    [Fact]
    public void Complete_ExpiredAttempt_ThrowsAttemptExpiredExceptionWithoutCompleting()
    {
        // Arrange
        var attempt = CreateAttempt(new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc));

        // Act
        Assert.Throws<AttemptExpiredException>(() => attempt.Complete(5, Array.Empty<AttemptAnswer>()));

        // Assert
        Assert.False(attempt.IsCompleted);
        Assert.Empty(attempt.Answers);
        Assert.Equal(0, attempt.Score);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(11)]
    public void Complete_ScoreOutsideAllowedRange_ThrowsArgumentOutOfRangeException(int score)
    {
        // Arrange
        var attempt = CreateAttempt();

        // Act
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() =>
            attempt.Complete(score, new[] { CreateAnswer() }));

        // Assert
        Assert.Equal("score", exception.ParamName);
        Assert.False(attempt.IsCompleted);
        Assert.Empty(attempt.Answers);
    }

    [Fact]
    public void Complete_NonzeroMaximumScoreWithNoAnswers_ThrowsEmptySubmissionException()
    {
        // Arrange
        var attempt = CreateAttempt();

        // Act
        Assert.Throws<EmptySubmissionException>(() => attempt.Complete(0, Array.Empty<AttemptAnswer>()));

        // Assert
        Assert.False(attempt.IsCompleted);
        Assert.Empty(attempt.Answers);
        Assert.Equal(0, attempt.Score);
    }

    [Fact]
    public void Complete_NullAnswer_ThrowsArgumentNullExceptionWithoutCompleting()
    {
        // Arrange
        var attempt = CreateAttempt();
        var answers = new AttemptAnswer[] { null! };

        // Act
        var exception = Assert.Throws<ArgumentNullException>(() => attempt.Complete(0, answers));

        // Assert
        Assert.Equal("answer", exception.ParamName);
        Assert.False(attempt.IsCompleted);
        Assert.Empty(attempt.Answers);
        Assert.Equal(0, attempt.Score);
    }

    [Fact]
    public void Complete_ValidSubmission_StoresAnswersAndCompletesAttempt()
    {
        // Arrange
        var attempt = CreateAttempt();
        var answer = CreateAnswer();
        var beforeCompletion = DateTime.UtcNow;

        // Act
        attempt.Complete(5, new[] { answer });
        var afterCompletion = DateTime.UtcNow;

        // Assert
        Assert.True(attempt.IsCompleted);
        Assert.Equal(5, attempt.Score);
        Assert.Same(answer, Assert.Single(attempt.Answers));
        Assert.InRange(attempt.CompletedAt!.Value, beforeCompletion, afterCompletion);
    }

    [Fact]
    public void Complete_ZeroMaximumScoreAndNoAnswers_CompletesAttempt()
    {
        // Arrange
        var attempt = CreateAttempt(maxScore: 0);

        // Act
        attempt.Complete(0, Array.Empty<AttemptAnswer>());

        // Assert
        Assert.True(attempt.IsCompleted);
        Assert.Equal(0, attempt.Score);
        Assert.Empty(attempt.Answers);
    }

    [Fact]
    public void Complete_AlreadyCompleted_ThrowsAttemptAlreadyCompletedException()
    {
        // Arrange
        var attempt = CreateAttempt();
        attempt.Complete(5, new[] { CreateAnswer() });

        // Act
        Assert.Throws<AttemptAlreadyCompletedException>(() =>
            attempt.Complete(4, new[] { CreateAnswer() }));

        // Assert
        Assert.Equal(5, attempt.Score);
        Assert.Single(attempt.Answers);
    }

    private static QuizAttempt CreateAttempt(DateTime? expiresAt = null, int maxScore = 10)
    {
        var startedAt = expiresAt.HasValue
            ? expiresAt.Value.AddDays(-1)
            : DateTime.UtcNow.AddDays(1);
        return new QuizAttempt(7, "user-id", startedAt, expiresAt ?? startedAt.AddHours(1), maxScore);
    }

    private static AttemptAnswer CreateAnswer()
    {
        return new AttemptAnswer(3, "Question", "Option", "Option", true, 5);
    }

}
