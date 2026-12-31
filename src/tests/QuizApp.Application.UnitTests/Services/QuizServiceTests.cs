using Moq;
using QuizApp.Application.DTOs.Quiz;
using QuizApp.Application.Interfaces;
using QuizApp.Application.Services;
using QuizApp.Domain.Entities;
using QuizApp.Domain.Enums;

namespace QuizApp.Application.UnitTests.Services;

public class QuizServiceTests
{
    [Fact]
    public async Task CreateQuizAsync_ValidQuiz_AddsQuizAndSavesChanges()
    {
        // Arrange
        var quizRepository = new Mock<IQuizRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        Quiz? addedQuiz = null;
        quizRepository.Setup(repository => repository.Add(It.IsAny<Quiz>()))
            .Callback<Quiz>(quiz => addedQuiz = quiz);
        unitOfWork.Setup(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        var service = new QuizService(quizRepository.Object, unitOfWork.Object);
        var newQuiz = new CreateQuizDto("Trivia", "A quick challenge", "General", DifficultyLevel.Medium, 15);
        const string userId = "user-42";

        // Act
        var publicCode = await service.CreateQuizAsync(newQuiz, userId);

        // Assert
        Assert.NotNull(addedQuiz);
        Assert.Equal("Trivia", addedQuiz.Title);
        Assert.Equal("A quick challenge", addedQuiz.Description);
        Assert.Equal("General", addedQuiz.Category);
        Assert.Equal(DifficultyLevel.Medium, addedQuiz.Difficulty);
        Assert.Equal(15, addedQuiz.TimeLimitMinutes);
        Assert.Equal(userId, addedQuiz.CreatedByUserId);
        Assert.False(string.IsNullOrWhiteSpace(publicCode));
        quizRepository.Verify(repository => repository.Add(It.IsAny<Quiz>()), Times.Once);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateQuizAsync_InvalidQuiz_DoesNotAddOrSave()
    {
        // Arrange
        var quizRepository = new Mock<IQuizRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var service = new QuizService(quizRepository.Object, unitOfWork.Object);
        var newQuiz = new CreateQuizDto(" ", "Description", "General", DifficultyLevel.Easy, 10);

        // Act
        await Assert.ThrowsAsync<ArgumentException>(() => service.CreateQuizAsync(newQuiz, "user-42"));

        // Assert
        quizRepository.Verify(repository => repository.Add(It.IsAny<Quiz>()), Times.Never);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetActiveQuizzesAsync_QuizzesExist_ReturnsSummariesWithQuestionCounts()
    {
        // Arrange
        var firstQuiz = new Quiz("First", "First description", "History", DifficultyLevel.Easy, 10, "creator-1");
        firstQuiz.Questions.Add(new Question(1, "Question one?", QuestionType.MultipleChoice, 0, 5));
        firstQuiz.Questions.Add(new Question(1, "Question two?", QuestionType.TrueFalse, 1, 3));
        var secondQuiz = new Quiz("Second", null, "Science", DifficultyLevel.Hard, 20, "creator-2");
        var quizRepository = new Mock<IQuizRepository>();
        quizRepository.Setup(repository => repository.GetActiveQuizzesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Quiz> { firstQuiz, secondQuiz });
        var service = new QuizService(quizRepository.Object, new Mock<IUnitOfWork>().Object);

        // Act
        var summaries = await service.GetActiveQuizzesAsync();

        // Assert
        Assert.Collection(
            summaries,
            summary =>
            {
                Assert.Equal(firstQuiz.PublicCode, summary.PublicCode);
                Assert.Equal("First", summary.Title);
                Assert.Equal("First description", summary.Description);
                Assert.Equal("History", summary.Category);
                Assert.Equal(DifficultyLevel.Easy, summary.Difficulty);
                Assert.Equal(10, summary.TimeLimitMinutes);
                Assert.Equal(2, summary.QuestionCount);
            },
            summary =>
            {
                Assert.Equal(secondQuiz.PublicCode, summary.PublicCode);
                Assert.Equal("Second", summary.Title);
                Assert.Null(summary.Description);
                Assert.Equal("Science", summary.Category);
                Assert.Equal(DifficultyLevel.Hard, summary.Difficulty);
                Assert.Equal(20, summary.TimeLimitMinutes);
                Assert.Equal(0, summary.QuestionCount);
            });
        quizRepository.Verify(repository => repository.GetActiveQuizzesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetActiveQuizzesAsync_NoActiveQuizzes_ReturnsEmptyList()
    {
        // Arrange
        var quizRepository = new Mock<IQuizRepository>();
        quizRepository.Setup(repository => repository.GetActiveQuizzesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(Array.Empty<Quiz>());
        var service = new QuizService(quizRepository.Object, new Mock<IUnitOfWork>().Object);

        // Act
        var quizzes = await service.GetActiveQuizzesAsync();

        // Assert
        Assert.Empty(quizzes);
        quizRepository.Verify(repository => repository.GetActiveQuizzesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Theory]
    [InlineData("owner-1", true)]
    [InlineData("visitor-2", false)]
    public async Task GetQuizDetailsAsync_QuizExists_MapsDetailsAndOwnerStatus(string userId, bool isOwner)
    {
        // Arrange
        const string publicCode = "QUIZ-CODE";
        var quiz = new Quiz("Ordered quiz", "Details", "Geography", DifficultyLevel.Medium, 25, "owner-1");
        var laterQuestion = new Question(1, "Second question?", QuestionType.TrueFalse, 2, 4);
        laterQuestion.AddOption("Yes", true);
        laterQuestion.AddOption("No", false);
        var earlierQuestion = new Question(1, "First question?", QuestionType.MultipleChoice, 0, 7);
        earlierQuestion.AddOption("Answer", true);
        quiz.Questions.Add(laterQuestion);
        quiz.Questions.Add(earlierQuestion);
        var quizRepository = new Mock<IQuizRepository>();
        quizRepository.Setup(repository => repository.GetQuizDetailsAsync(
                publicCode, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(quiz);
        var service = new QuizService(quizRepository.Object, new Mock<IUnitOfWork>().Object);

        // Act
        var details = await service.GetQuizDetailsAsync(publicCode, userId);

        // Assert
        Assert.NotNull(details);
        Assert.Equal(quiz.PublicCode, details.PublicCode);
        Assert.Equal("Ordered quiz", details.Title);
        Assert.Equal("Details", details.Description);
        Assert.Equal("Geography", details.Category);
        Assert.Equal(DifficultyLevel.Medium, details.Difficulty);
        Assert.Equal(QuizStatus.Draft, details.Status);
        Assert.Equal(25, details.TimeLimitMinutes);
        Assert.Equal(isOwner, details.IsOwner);
        Assert.Collection(
            details.Questions,
            question =>
            {
                Assert.Equal("First question?", question.Text);
                Assert.Equal(QuestionType.MultipleChoice, question.QuestionType);
                Assert.Equal(7, question.Points);
                Assert.Collection(question.Options, option =>
                {
                    Assert.Equal(0, option.Id);
                    Assert.Equal("Answer", option.Text);
                });
            },
            question =>
            {
                Assert.Equal("Second question?", question.Text);
                Assert.Equal(QuestionType.TrueFalse, question.QuestionType);
                Assert.Equal(4, question.Points);
                Assert.Collection(
                    question.Options,
                    option => Assert.Equal("Yes", option.Text),
                    option => Assert.Equal("No", option.Text));
            });
        quizRepository.Verify(repository => repository.GetQuizDetailsAsync(
            publicCode, userId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetQuizDetailsAsync_QuizDoesNotExist_ReturnsNull()
    {
        // Arrange
        const string publicCode = "missing-code";
        const string userId = "user-42";
        var quizRepository = new Mock<IQuizRepository>();
        quizRepository.Setup(repository => repository.GetQuizDetailsAsync(
                publicCode, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Quiz?)null);
        var unitOfWork = new Mock<IUnitOfWork>();
        var service = new QuizService(quizRepository.Object, unitOfWork.Object);

        // Act
        var details = await service.GetQuizDetailsAsync(publicCode, userId);

        // Assert
        Assert.Null(details);
        quizRepository.Verify(repository => repository.GetQuizDetailsAsync(
            publicCode, userId, It.IsAny<CancellationToken>()), Times.Once);
        quizRepository.Verify(repository => repository.Add(It.IsAny<Quiz>()), Times.Never);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AddQuestionAsync_NullQuestion_ThrowsWithoutRepositoryInteractions()
    {
        // Arrange
        var quizRepository = new Mock<IQuizRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var service = new QuizService(quizRepository.Object, unitOfWork.Object);

        // Act
        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            service.AddQuestionAsync("quiz-code", "user-42", null!));

        // Assert
        quizRepository.Verify(repository => repository.GetDraftQuizForOwnerAsync(
            It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        quizRepository.Verify(repository => repository.GetNextQuestionDisplayOrderAsync(
            It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        quizRepository.Verify(repository => repository.AddQuestion(It.IsAny<Question>()), Times.Never);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task AddQuestionAsync_QuizNotFound_ThrowsAndSkipsQuestionPersistence()
    {
        // Arrange
        const string publicCode = "missing-code";
        const string userId = "owner-42";
        var quizRepository = new Mock<IQuizRepository>();
        quizRepository.Setup(repository => repository.GetDraftQuizForOwnerAsync(
                publicCode, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Quiz?)null);
        var unitOfWork = new Mock<IUnitOfWork>();
        var service = new QuizService(quizRepository.Object, unitOfWork.Object);
        var question = new CreateQuestionDto("Question?", QuestionType.MultipleChoice, 5, []);

        // Act
        await Assert.ThrowsAsync<QuizApp.Application.Exceptions.EntityNotFoundException>(() =>
            service.AddQuestionAsync(publicCode, userId, question));

        // Assert
        quizRepository.Verify(repository => repository.GetDraftQuizForOwnerAsync(
            publicCode, userId, It.IsAny<CancellationToken>()), Times.Once);
        quizRepository.Verify(repository => repository.GetNextQuestionDisplayOrderAsync(
            It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        quizRepository.Verify(repository => repository.AddQuestion(It.IsAny<Question>()), Times.Never);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RemoveQuestionAsync_DraftQuestionExists_DeletesQuestionAndSavesChanges()
    {
        // Arrange
        const int questionId = 7;
        const string publicCode = "QUIZ-CODE";
        const string userId = "owner-42";
        var question = new Question(1, "Question?", QuestionType.TrueFalse, 0, 5);
        var quizRepository = new Mock<IQuizRepository>();
        quizRepository.Setup(repository => repository.GetDraftQuestionForOwnerAsync(
                questionId, publicCode, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(question);
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);
        var service = new QuizService(quizRepository.Object, unitOfWork.Object);

        // Act
        var returnedPublicCode = await service.RemoveQuestionAsync(questionId, publicCode, userId);

        // Assert
        Assert.True(question.IsDeleted);
        Assert.Equal(publicCode, returnedPublicCode);
        quizRepository.Verify(repository => repository.GetDraftQuestionForOwnerAsync(
            questionId, publicCode, userId, It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }


    [Fact]
    public async Task RemoveQuestionAsync_QuestionNotFound_ThrowsAndDoesNotSave()
    {
        // Arrange
        const int questionId = 7;
        const string publicCode = "QUIZ-CODE";
        const string userId = "owner-42";
        var quizRepository = new Mock<IQuizRepository>();
        quizRepository.Setup(repository => repository.GetDraftQuestionForOwnerAsync(
                questionId, publicCode, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Question?)null);
        var unitOfWork = new Mock<IUnitOfWork>();
        var service = new QuizService(quizRepository.Object, unitOfWork.Object);

        // Act
        await Assert.ThrowsAsync<QuizApp.Application.Exceptions.EntityNotFoundException>(() =>
            service.RemoveQuestionAsync(questionId, publicCode, userId));

        // Assert
        quizRepository.Verify(repository => repository.GetDraftQuestionForOwnerAsync(
            questionId, publicCode, userId, It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RemoveQuizAsync_DraftQuizExists_DeletesQuizAndSavesChanges()
    {
        // Arrange
        const string publicCode = "QUIZ-CODE";
        const string userId = "owner-42";
        var quiz = new Quiz("Trivia", null, "General", DifficultyLevel.Medium, 15, userId);
        var quizRepository = new Mock<IQuizRepository>();
        quizRepository.Setup(repository => repository.GetQuizForOwnerAsync(
                publicCode, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(quiz);
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(work => work.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var service = new QuizService(quizRepository.Object, unitOfWork.Object);

        // Act
        await service.RemoveQuizAsync(publicCode, userId);

        // Assert
        Assert.True(quiz.IsDeleted);
        quizRepository.Verify(repository => repository.GetQuizForOwnerAsync(
            publicCode, userId, It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RemoveQuizAsync_QuizNotFound_ThrowsAndDoesNotSave()
    {
        // Arrange
        const string publicCode = "missing-code";
        const string userId = "owner-42";
        var quizRepository = new Mock<IQuizRepository>();
        quizRepository.Setup(repository => repository.GetQuizForOwnerAsync(
                publicCode, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Quiz?)null);
        var unitOfWork = new Mock<IUnitOfWork>();
        var service = new QuizService(quizRepository.Object, unitOfWork.Object);

        // Act
        await Assert.ThrowsAsync<QuizApp.Application.Exceptions.EntityNotFoundException>(() =>
            service.RemoveQuizAsync(publicCode, userId));

        // Assert
        quizRepository.Verify(repository => repository.GetQuizForOwnerAsync(
            publicCode, userId, It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task RemoveQuizAsync_ActiveQuizExists_ThrowsAndDoesNotSave()
    {
        // Arrange
        const string publicCode = "QUIZ-CODE";
        const string userId = "owner-42";
        var quiz = new Quiz("Trivia", null, "General", DifficultyLevel.Medium, 15, userId);
        quiz.Publish();
        var quizRepository = new Mock<IQuizRepository>();
        quizRepository.Setup(repository => repository.GetQuizForOwnerAsync(
                publicCode, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(quiz);
        var unitOfWork = new Mock<IUnitOfWork>();
        var service = new QuizService(quizRepository.Object, unitOfWork.Object);

        // Act
        await Assert.ThrowsAsync<QuizApp.Domain.Exceptions.QuizCannotBeDeletedException>(() =>
            service.RemoveQuizAsync(publicCode, userId));

        // Assert
        Assert.False(quiz.IsDeleted);
        quizRepository.Verify(repository => repository.GetQuizForOwnerAsync(
            publicCode, userId, It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task PublishAsync_DraftQuizExists_PublishesQuizAndSavesChanges()
    {
        // Arrange
        const string publicCode = "QUIZ-CODE";
        const string userId = "owner-42";
        var quiz = new Quiz("Trivia", null, "General", DifficultyLevel.Medium, 15, userId);
        var quizRepository = new Mock<IQuizRepository>();
        quizRepository.Setup(repository => repository.GetDraftQuizForOwnerAsync(
                publicCode, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(quiz);
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(work => work.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var service = new QuizService(quizRepository.Object, unitOfWork.Object);

        // Act
        await service.PublishAsync(publicCode, userId);

        // Assert
        Assert.Equal(QuizStatus.Active, quiz.Status);
        quizRepository.Verify(repository => repository.GetDraftQuizForOwnerAsync(
            publicCode, userId, It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task PublishAsync_QuizNotFound_ThrowsAndDoesNotSave()
    {
        // Arrange
        const string publicCode = "missing-code";
        const string userId = "owner-42";
        var quizRepository = new Mock<IQuizRepository>();
        quizRepository.Setup(repository => repository.GetDraftQuizForOwnerAsync(
                publicCode, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Quiz?)null);
        var unitOfWork = new Mock<IUnitOfWork>();
        var service = new QuizService(quizRepository.Object, unitOfWork.Object);

        // Act
        await Assert.ThrowsAsync<QuizApp.Application.Exceptions.EntityNotFoundException>(() =>
            service.PublishAsync(publicCode, userId));

        // Assert
        quizRepository.Verify(repository => repository.GetDraftQuizForOwnerAsync(
            publicCode, userId, It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ArchiveAsync_ActiveQuizExists_ArchivesQuizAndSavesChanges()
    {
        // Arrange
        const string publicCode = "QUIZ-CODE";
        const string userId = "owner-42";
        var quiz = new Quiz("Trivia", null, "General", DifficultyLevel.Medium, 15, userId);
        quiz.Publish();
        var quizRepository = new Mock<IQuizRepository>();
        quizRepository.Setup(repository => repository.GetActiveQuizForOwnerAsync(
                publicCode, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(quiz);
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(work => work.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var service = new QuizService(quizRepository.Object, unitOfWork.Object);

        // Act
        await service.ArchiveAsync(publicCode, userId);

        // Assert
        Assert.Equal(QuizStatus.Archived, quiz.Status);
        quizRepository.Verify(repository => repository.GetActiveQuizForOwnerAsync(
            publicCode, userId, It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ArchiveAsync_QuizNotFound_ThrowsAndDoesNotSave()
    {
        // Arrange
        const string publicCode = "missing-code";
        const string userId = "owner-42";
        var quizRepository = new Mock<IQuizRepository>();
        quizRepository.Setup(repository => repository.GetActiveQuizForOwnerAsync(
                publicCode, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Quiz?)null);
        var unitOfWork = new Mock<IUnitOfWork>();
        var service = new QuizService(quizRepository.Object, unitOfWork.Object);

        // Act
        await Assert.ThrowsAsync<QuizApp.Application.Exceptions.EntityNotFoundException>(() =>
            service.ArchiveAsync(publicCode, userId));

        // Assert
        quizRepository.Verify(repository => repository.GetActiveQuizForOwnerAsync(
            publicCode, userId, It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task ReopenAsync_ArchivedQuizExists_ReopensQuizAndSavesChanges()
    {
        // Arrange
        const string publicCode = "QUIZ-CODE";
        const string userId = "owner-42";
        var quiz = new Quiz("Trivia", null, "General", DifficultyLevel.Medium, 15, userId);
        quiz.Publish();
        quiz.Archive();
        var quizRepository = new Mock<IQuizRepository>();
        quizRepository.Setup(repository => repository.GetArchivedQuizForOwnerAsync(
                publicCode, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(quiz);
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(work => work.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var service = new QuizService(quizRepository.Object, unitOfWork.Object);

        // Act
        await service.ReopenAsync(publicCode, userId);

        // Assert
        Assert.Equal(QuizStatus.Active, quiz.Status);
        quizRepository.Verify(repository => repository.GetArchivedQuizForOwnerAsync(
            publicCode, userId, It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ReopenAsync_QuizNotFound_ThrowsAndDoesNotSave()
    {
        // Arrange
        const string publicCode = "missing-code";
        const string userId = "owner-42";
        var quizRepository = new Mock<IQuizRepository>();
        quizRepository.Setup(repository => repository.GetArchivedQuizForOwnerAsync(
                publicCode, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Quiz?)null);
        var unitOfWork = new Mock<IUnitOfWork>();
        var service = new QuizService(quizRepository.Object, unitOfWork.Object);

        // Act
        await Assert.ThrowsAsync<QuizApp.Application.Exceptions.EntityNotFoundException>(() =>
            service.ReopenAsync(publicCode, userId));

        // Assert
        quizRepository.Verify(repository => repository.GetArchivedQuizForOwnerAsync(
            publicCode, userId, It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetQuizForEditAsync_QuizExists_ReturnsEditDetails()
    {
        // Arrange
        const string publicCode = "QUIZ-CODE";
        const string userId = "owner-42";
        var quiz = new Quiz("Trivia", "Description", "General", DifficultyLevel.Hard, 20, userId);
        var quizRepository = new Mock<IQuizRepository>();
        quizRepository.Setup(repository => repository.GetQuizForEditAsync(
                publicCode, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(quiz);
        var service = new QuizService(quizRepository.Object, new Mock<IUnitOfWork>().Object);

        // Act
        var result = await service.GetQuizForEditAsync(publicCode, userId);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(quiz.PublicCode, result.PublicCode);
        Assert.Equal("Trivia", result.Title);
        Assert.Equal("Description", result.Description);
        Assert.Equal("General", result.Category);
        Assert.Equal(DifficultyLevel.Hard, result.Difficulty);
        Assert.Equal(20, result.TimeLimitMinutes);
        quizRepository.Verify(repository => repository.GetQuizForEditAsync(
            publicCode, userId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetQuizForEditAsync_QuizDoesNotExist_ReturnsNull()
    {
        // Arrange
        const string publicCode = "missing-code";
        const string userId = "owner-42";
        var quizRepository = new Mock<IQuizRepository>();
        quizRepository.Setup(repository => repository.GetQuizForEditAsync(
                publicCode, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Quiz?)null);
        var unitOfWork = new Mock<IUnitOfWork>();
        var service = new QuizService(quizRepository.Object, unitOfWork.Object);

        // Act
        var result = await service.GetQuizForEditAsync(publicCode, userId);

        // Assert
        Assert.Null(result);
        quizRepository.Verify(repository => repository.GetQuizForEditAsync(
            publicCode, userId, It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateQuizAsync_NullDto_ThrowsWithoutRepositoryOrSave()
    {
        // Arrange
        var quizRepository = new Mock<IQuizRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var service = new QuizService(quizRepository.Object, unitOfWork.Object);

        // Act
        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            service.UpdateQuizAsync("QUIZ-CODE", "owner-42", null!));

        // Assert
        quizRepository.Verify(repository => repository.GetDraftQuizForOwnerAsync(
            It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateQuizAsync_QuizExists_UpdatesDetailsAndSavesOnce()
    {
        // Arrange
        const string publicCode = "QUIZ-CODE";
        const string userId = "owner-42";
        var quiz = new Quiz("Old title", "Old description", "Old category", DifficultyLevel.Easy, 10, userId);
        var quizRepository = new Mock<IQuizRepository>();
        quizRepository.Setup(repository => repository.GetDraftQuizForOwnerAsync(
                publicCode, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(quiz);
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(work => work.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var service = new QuizService(quizRepository.Object, unitOfWork.Object);
        var dto = new EditQuizDto(publicCode, "Updated title", "Updated description", "Science", DifficultyLevel.Hard, 30);

        // Act
        await service.UpdateQuizAsync(publicCode, userId, dto);

        // Assert
        Assert.Equal("Updated title", quiz.Title);
        Assert.Equal("Updated description", quiz.Description);
        Assert.Equal("Science", quiz.Category);
        Assert.Equal(DifficultyLevel.Hard, quiz.Difficulty);
        Assert.Equal(30, quiz.TimeLimitMinutes);
        quizRepository.Verify(repository => repository.GetDraftQuizForOwnerAsync(
            publicCode, userId, It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateQuizAsync_QuizNotFound_ThrowsAndDoesNotSave()
    {
        // Arrange
        const string publicCode = "missing-code";
        const string userId = "owner-42";
        var quizRepository = new Mock<IQuizRepository>();
        quizRepository.Setup(repository => repository.GetDraftQuizForOwnerAsync(
                publicCode, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Quiz?)null);
        var unitOfWork = new Mock<IUnitOfWork>();
        var service = new QuizService(quizRepository.Object, unitOfWork.Object);
        var dto = new EditQuizDto(publicCode, "Updated title", null, "Science", DifficultyLevel.Hard, 30);

        // Act
        await Assert.ThrowsAsync<QuizApp.Application.Exceptions.EntityNotFoundException>(() =>
            service.UpdateQuizAsync(publicCode, userId, dto));

        // Assert
        quizRepository.Verify(repository => repository.GetDraftQuizForOwnerAsync(
            publicCode, userId, It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task GetQuestionForEditAsync_QuestionExists_ReturnsQuestionAndOptionSlots()
    {
        // Arrange
        const int questionId = 12;
        const string publicCode = "QUIZ-CODE";
        const string userId = "owner-42";
        var question = new Question(1, "What is 2+2?", QuestionType.MultipleChoice, 0, 5);
        question.AddOption("Four", true);
        question.AddOption("Five", false);
        var quizRepository = new Mock<IQuizRepository>();
        quizRepository.Setup(repository => repository.GetQuestionForEditAsync(
                questionId, publicCode, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(question);
        var service = new QuizService(quizRepository.Object, new Mock<IUnitOfWork>().Object);

        // Act
        var result = await service.GetQuestionForEditAsync(questionId, publicCode, userId);

        // Assert
        Assert.Equal(0, result.Id);
        Assert.Equal(publicCode, result.QuizPublicCode);
        Assert.Equal("What is 2+2?", result.Text);
        Assert.Equal(QuestionType.MultipleChoice, result.QuestionType);
        Assert.Equal(5, result.Points);
        Assert.Collection(
            result.Options,
            option =>
            {
                Assert.Equal("Four", option.Text);
                Assert.True(option.IsCorrect);
            },
            option =>
            {
                Assert.Equal("Five", option.Text);
                Assert.False(option.IsCorrect);
            });
        quizRepository.Verify(repository => repository.GetQuestionForEditAsync(
            questionId, publicCode, userId, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetQuestionForEditAsync_QuestionDoesNotExist_ThrowsNotFound()
    {
        // Arrange
        const int questionId = 12;
        const string publicCode = "QUIZ-CODE";
        const string userId = "owner-42";
        var quizRepository = new Mock<IQuizRepository>();
        quizRepository.Setup(repository => repository.GetQuestionForEditAsync(
                questionId, publicCode, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Question?)null);
        var unitOfWork = new Mock<IUnitOfWork>();
        var service = new QuizService(quizRepository.Object, unitOfWork.Object);

        // Act
        await Assert.ThrowsAsync<QuizApp.Application.Exceptions.EntityNotFoundException>(() =>
            service.GetQuestionForEditAsync(questionId, publicCode, userId));

        // Assert
        quizRepository.Verify(repository => repository.GetQuestionForEditAsync(
            questionId, publicCode, userId, It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateQuestionAsync_NullDto_ThrowsWithoutRepositoryOrSave()
    {
        // Arrange
        var quizRepository = new Mock<IQuizRepository>();
        var unitOfWork = new Mock<IUnitOfWork>();
        var service = new QuizService(quizRepository.Object, unitOfWork.Object);

        // Act
        await Assert.ThrowsAsync<ArgumentNullException>(() =>
            service.UpdateQuestionAsync(12, "QUIZ-CODE", "owner-42", null!));

        // Assert
        quizRepository.Verify(repository => repository.GetDraftQuestionForOwnerAsync(
            It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateQuestionAsync_QuestionExists_ReplacesValidOptionsAndSavesOnce()
    {
        // Arrange
        const int questionId = 12;
        const string publicCode = "QUIZ-CODE";
        const string userId = "owner-42";
        var question = new Question(1, "Old question?", QuestionType.MultipleChoice, 0, 5);
        question.AddOption("Old option", true);
        var quizRepository = new Mock<IQuizRepository>();
        quizRepository.Setup(repository => repository.GetDraftQuestionForOwnerAsync(
                questionId, publicCode, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(question);
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(work => work.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var service = new QuizService(quizRepository.Object, unitOfWork.Object);
        var dto = new EditQuestionDto(
            questionId,
            publicCode,
            "Updated question?",
            QuestionType.TrueFalse,
            8,
            [
                new OptionSlotDto("True", true),
                null!,
                new OptionSlotDto("   ", false),
                new OptionSlotDto("False", false)
            ]);

        // Act
        await service.UpdateQuestionAsync(questionId, publicCode, userId, dto);

        // Assert
        Assert.Equal("Updated question?", question.Text);
        Assert.Equal(QuestionType.TrueFalse, question.QuestionType);
        Assert.Equal(8, question.Points);
        Assert.Collection(
            question.Options,
            option =>
            {
                Assert.Equal("True", option.Text);
                Assert.True(option.IsCorrect);
            },
            option =>
            {
                Assert.Equal("False", option.Text);
                Assert.False(option.IsCorrect);
            });
        quizRepository.Verify(repository => repository.GetDraftQuestionForOwnerAsync(
            questionId, publicCode, userId, It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateQuestionAsync_NullOptions_ClearsExistingOptionsAndSavesOnce()
    {
        // Arrange
        const int questionId = 12;
        const string publicCode = "QUIZ-CODE";
        const string userId = "owner-42";
        var question = new Question(1, "Old question?", QuestionType.MultipleChoice, 0, 5);
        question.AddOption("Old option", true);
        var quizRepository = new Mock<IQuizRepository>();
        quizRepository.Setup(repository => repository.GetDraftQuestionForOwnerAsync(
                questionId, publicCode, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(question);
        var unitOfWork = new Mock<IUnitOfWork>();
        unitOfWork.Setup(work => work.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        var service = new QuizService(quizRepository.Object, unitOfWork.Object);
        var dto = new EditQuestionDto(
            questionId, publicCode, "Updated question?", QuestionType.MultipleChoice, 8, null!);

        // Act
        await service.UpdateQuestionAsync(questionId, publicCode, userId, dto);

        // Assert
        Assert.Equal("Updated question?", question.Text);
        Assert.Empty(question.Options);
        quizRepository.Verify(repository => repository.GetDraftQuestionForOwnerAsync(
            questionId, publicCode, userId, It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateQuestionAsync_QuestionNotFound_ThrowsAndDoesNotSave()
    {
        // Arrange
        const int questionId = 12;
        const string publicCode = "missing-code";
        const string userId = "owner-42";
        var quizRepository = new Mock<IQuizRepository>();
        quizRepository.Setup(repository => repository.GetDraftQuestionForOwnerAsync(
                questionId, publicCode, userId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Question?)null);
        var unitOfWork = new Mock<IUnitOfWork>();
        var service = new QuizService(quizRepository.Object, unitOfWork.Object);
        var dto = new EditQuestionDto(questionId, publicCode, "Updated?", QuestionType.TrueFalse, 5, []);

        // Act
        await Assert.ThrowsAsync<QuizApp.Application.Exceptions.EntityNotFoundException>(() =>
            service.UpdateQuestionAsync(questionId, publicCode, userId, dto));

        // Assert
        quizRepository.Verify(repository => repository.GetDraftQuestionForOwnerAsync(
            questionId, publicCode, userId, It.IsAny<CancellationToken>()), Times.Once);
        unitOfWork.Verify(work => work.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

}
