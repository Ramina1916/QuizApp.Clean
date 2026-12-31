using Moq;
using QuizApp.Application.Interfaces;
using QuizApp.Application.Services;

namespace QuizApp.Application.UnitTests.Services;

public class QuizAttemptServiceTests
{

    [Fact]
    public async Task GetHistoryAsync_NoAttempts_ReturnsEmptyHistory()
    {
        // Arrange
        var grading = new Mock<IQuizGradingService>();
        var attemptRepository = new Mock<IQuizAttemptRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var quizRepository = new Mock<IQuizRepository>();
        attemptRepository
            .Setup(repository => repository.GetHistoryAsync("user-id", It.IsAny<CancellationToken>()))
            .ReturnsAsync((IReadOnlyList<QuizApp.Domain.Entities.QuizAttempt>)Array.Empty<QuizApp.Domain.Entities.QuizAttempt>());
        var service = new QuizAttemptService(grading.Object, attemptRepository.Object, unitOfWork.Object, quizRepository.Object);

        // Act
        var result = await service.GetHistoryAsync("user-id");

        // Assert
        Assert.Empty(result);
        attemptRepository.Verify(repository => repository.GetHistoryAsync("user-id", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetTakeQuizAsync_AttemptDoesNotExist_ReturnsNull()
    {
        // Arrange
        var grading = new Mock<IQuizGradingService>();
        var attemptRepository = new Mock<IQuizAttemptRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var quizRepository = new Mock<IQuizRepository>();
        attemptRepository
            .Setup(repository => repository.GetForTakingAsync("attempt-code", "user-id", It.IsAny<CancellationToken>()))
            .ReturnsAsync((QuizApp.Domain.Entities.QuizAttempt?)null);
        var service = new QuizAttemptService(grading.Object, attemptRepository.Object, unitOfWork.Object, quizRepository.Object);

        // Act
        var result = await service.GetTakeQuizAsync("attempt-code", "user-id");

        // Assert
        Assert.Null(result);
        attemptRepository.Verify(repository => repository.GetForTakingAsync("attempt-code", "user-id", It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public void Constructor_DependenciesProvided_CreatesService()
    {
        // Arrange
        var grading = new Mock<IQuizGradingService>();
        var attemptRepository = new Mock<IQuizAttemptRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var quizRepository = new Mock<IQuizRepository>();

        // Act
        var service = new QuizAttemptService(grading.Object, attemptRepository.Object, unitOfWork.Object, quizRepository.Object);

        // Assert
        Assert.NotNull(service);
    }

    [Fact]
    public async Task GetTakeQuizAsync_AttemptIsExpired_ExpiresAttemptAndThrows()
    {
        // Arrange
        var grading = new Mock<IQuizGradingService>();
        var attemptRepository = new Mock<IQuizAttemptRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var quizRepository = new Mock<IQuizRepository>();
        var attempt = CreateAttempt(new DateTime(2000, 1, 2, 0, 0, 0, DateTimeKind.Utc));
        attemptRepository
            .Setup(repository => repository.GetForTakingAsync("attempt-code", "user-id", It.IsAny<CancellationToken>()))
            .ReturnsAsync(attempt);
        var service = new QuizAttemptService(grading.Object, attemptRepository.Object, unitOfWork.Object, quizRepository.Object);

        // Act
        await Assert.ThrowsAsync<QuizApp.Domain.Exceptions.AttemptExpiredException>(
            () => service.GetTakeQuizAsync("attempt-code", "user-id"));

        // Assert
        Assert.True(attempt.IsCompleted);
        attemptRepository.Verify(repository => repository.GetForTakingAsync("attempt-code", "user-id", It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task StartAttemptAsync_QuizDoesNotExist_ThrowsAndDoesNotPersist()
    {
        // Arrange
        var grading = new Mock<IQuizGradingService>();
        var attemptRepository = new Mock<IQuizAttemptRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var quizRepository = new Mock<IQuizRepository>();
        quizRepository
            .Setup(repository => repository.GetActiveQuizForAttemptAsync("quiz-code", It.IsAny<CancellationToken>()))
            .ReturnsAsync((QuizApp.Domain.Entities.Quiz?)null);
        var service = new QuizAttemptService(grading.Object, attemptRepository.Object, unitOfWork.Object, quizRepository.Object);

        // Act
        await Assert.ThrowsAsync<QuizApp.Application.Exceptions.EntityNotFoundException>(
            () => service.StartAttemptAsync("quiz-code", "user-id"));

        // Assert
        quizRepository.Verify(repository => repository.GetActiveQuizForAttemptAsync("quiz-code", It.IsAny<CancellationToken>()), Times.Once);
        attemptRepository.Verify(repository => repository.Add(It.IsAny<QuizApp.Domain.Entities.QuizAttempt>()), Times.Never);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task SubmitAsync_AttemptDoesNotExist_ThrowsAndDoesNotGradeOrPersist()
    {
        // Arrange
        var grading = new Mock<IQuizGradingService>();
        var attemptRepository = new Mock<IQuizAttemptRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var quizRepository = new Mock<IQuizRepository>();
        attemptRepository
            .Setup(repository => repository.GetForSubmissionAsync("attempt-code", "user-id", It.IsAny<CancellationToken>()))
            .ReturnsAsync((QuizApp.Domain.Entities.QuizAttempt?)null);
        var service = new QuizAttemptService(grading.Object, attemptRepository.Object, unitOfWork.Object, quizRepository.Object);

        // Act
        await Assert.ThrowsAsync<QuizApp.Application.Exceptions.EntityNotFoundException>(
            () => service.SubmitAsync("attempt-code", "user-id", []));

        // Assert
        attemptRepository.Verify(repository => repository.GetForSubmissionAsync("attempt-code", "user-id", It.IsAny<CancellationToken>()), Times.Once);
        grading.Verify(gradeService => gradeService.Grade(It.IsAny<QuizApp.Domain.Entities.Quiz>(), It.IsAny<List<QuizApp.Application.DTOs.Attempt.SubmittedAnswerDto>>()), Times.Never);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task SubmitAsync_AttemptIsExpired_ExpiresAttemptAndThrows()
    {
        // Arrange
        var grading = new Mock<IQuizGradingService>();
        var attemptRepository = new Mock<IQuizAttemptRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var quizRepository = new Mock<IQuizRepository>();
        var attempt = CreateAttempt(new DateTime(2000, 1, 2, 0, 0, 0, DateTimeKind.Utc));
        attemptRepository
            .Setup(repository => repository.GetForSubmissionAsync("attempt-code", "user-id", It.IsAny<CancellationToken>()))
            .ReturnsAsync(attempt);
        var service = new QuizAttemptService(grading.Object, attemptRepository.Object, unitOfWork.Object, quizRepository.Object);

        // Act
        await Assert.ThrowsAsync<QuizApp.Domain.Exceptions.AttemptExpiredException>(
            () => service.SubmitAsync("attempt-code", "user-id", []));

        // Assert
        Assert.True(attempt.IsCompleted);
        attemptRepository.Verify(repository => repository.GetForSubmissionAsync("attempt-code", "user-id", It.IsAny<CancellationToken>()), Times.Once);
        grading.Verify(gradeService => gradeService.Grade(It.IsAny<QuizApp.Domain.Entities.Quiz>(), It.IsAny<List<QuizApp.Application.DTOs.Attempt.SubmittedAnswerDto>>()), Times.Never);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task SubmitAsync_AttemptIsAlreadyCompleted_ReturnsExistingCodeWithoutGradingOrSaving()
    {
        // Arrange
        var grading = new Mock<IQuizGradingService>();
        var attemptRepository = new Mock<IQuizAttemptRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var quizRepository = new Mock<IQuizRepository>();
        var attempt = CreateAttempt(new DateTime(2100, 1, 2, 0, 0, 0, DateTimeKind.Utc));
        attempt.Complete(0, []);
        attemptRepository
            .Setup(repository => repository.GetForSubmissionAsync("attempt-code", "user-id", It.IsAny<CancellationToken>()))
            .ReturnsAsync(attempt);
        var service = new QuizAttemptService(grading.Object, attemptRepository.Object, unitOfWork.Object, quizRepository.Object);

        // Act
        var result = await service.SubmitAsync("attempt-code", "user-id", null!);

        // Assert
        Assert.Equal(attempt.PublicCode, result);
        attemptRepository.Verify(repository => repository.GetForSubmissionAsync("attempt-code", "user-id", It.IsAny<CancellationToken>()), Times.Once);
        grading.Verify(gradeService => gradeService.Grade(It.IsAny<QuizApp.Domain.Entities.Quiz>(), It.IsAny<List<QuizApp.Application.DTOs.Attempt.SubmittedAnswerDto>>()), Times.Never);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetResultAsync_AttemptDoesNotExist_ReturnsNull()
    {
        // Arrange
        var grading = new Mock<IQuizGradingService>();
        var attemptRepository = new Mock<IQuizAttemptRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var quizRepository = new Mock<IQuizRepository>();
        attemptRepository
            .Setup(repository => repository.GetCompletedAsync("attempt-code", "user-id", It.IsAny<CancellationToken>()))
            .ReturnsAsync((QuizApp.Domain.Entities.QuizAttempt?)null);
        var service = new QuizAttemptService(grading.Object, attemptRepository.Object, unitOfWork.Object, quizRepository.Object);

        // Act
        var result = await service.GetResultAsync("attempt-code", "user-id");

        // Assert
        Assert.Null(result);
        attemptRepository.Verify(repository => repository.GetCompletedAsync("attempt-code", "user-id", It.IsAny<CancellationToken>()), Times.Once);
    }

    private static QuizApp.Domain.Entities.QuizAttempt CreateAttempt(DateTime expiresAt)
    {
        return new QuizApp.Domain.Entities.QuizAttempt(
            1,
            "user-id",
            expiresAt.AddMinutes(-1),
            expiresAt,
            0);
    }

}
