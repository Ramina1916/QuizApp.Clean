using Microsoft.EntityFrameworkCore;
using QuizApp.Infrastructure.Persistence;
using QuizApp.Infrastructure.Persistence.Repositories;
using QuizApp.Domain.Entities;
using QuizApp.Domain.Enums;

namespace QuizApp.Infrastructure.UnitTests.Persistence.Repositories;

public class QuizRepositoryTests
{
    [Fact]
    public void Constructor_WithApplicationDbContext_CreatesRepository()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=(local);Database=QuizRepositoryTests;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        using var context = new ApplicationDbContext(options);

        // Act
        var repository = new QuizRepository(context);

        // Assert
        Assert.IsType<QuizRepository>(repository);
    }


    [Fact]
    public async Task GetActiveQuizzesAsync_WhenCancellationIsRequested_ThrowsOperationCanceledException()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=(local);Database=QuizRepositoryTests;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        using var context = new ApplicationDbContext(options);
        var repository = new QuizRepository(context);
        using var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.GetActiveQuizzesAsync(cancellationTokenSource.Token));
    }

    [Fact]
    public async Task GetQuizDetailsAsync_WhenCancellationIsRequested_ThrowsOperationCanceledException()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=(local);Database=QuizRepositoryTests;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        using var context = new ApplicationDbContext(options);
        var repository = new QuizRepository(context);
        using var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.GetQuizDetailsAsync("quiz-code", "user-id", cancellationTokenSource.Token));
    }

    [Fact]
    public async Task GetQuizForOwnerAsync_WhenCancellationIsRequested_ThrowsOperationCanceledException()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=(local);Database=QuizRepositoryTests;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        using var context = new ApplicationDbContext(options);
        var repository = new QuizRepository(context);
        using var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.GetQuizForOwnerAsync("quiz-code", "user-id", cancellationTokenSource.Token));
    }

    [Fact]
    public async Task GetDraftQuizForOwnerAsync_WhenCancellationIsRequested_ThrowsOperationCanceledException()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=(local);Database=QuizRepositoryTests;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        using var context = new ApplicationDbContext(options);
        var repository = new QuizRepository(context);
        using var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.GetDraftQuizForOwnerAsync("quiz-code", "user-id", cancellationTokenSource.Token));
    }

    [Fact]
    public async Task GetQuizForEditAsync_WhenCancellationIsRequested_ThrowsOperationCanceledException()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=(local);Database=QuizRepositoryTests;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        using var context = new ApplicationDbContext(options);
        var repository = new QuizRepository(context);
        using var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.GetQuizForEditAsync("quiz-code", "user-id", cancellationTokenSource.Token));
    }


    [Fact]
    public void AddQuestion_WhenQuestionIsProvided_TracksQuestionAsAdded()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=(local);Database=QuizRepositoryTests;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        using var context = new ApplicationDbContext(options);
        var repository = new QuizRepository(context);
        var question = new Question(1, "What is 2 + 2?", QuestionType.MultipleChoice, 0, 1);

        // Act
        repository.AddQuestion(question);

        // Assert
        Assert.Equal(EntityState.Added, context.Entry(question).State);
    }



    [Fact]
    public async Task GetActiveQuizForAttemptAsync_WhenCancellationIsRequested_ThrowsOperationCanceledException()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=(local);Database=QuizRepositoryTests;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        using var context = new ApplicationDbContext(options);
        var repository = new QuizRepository(context);
        using var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.GetActiveQuizForAttemptAsync("quiz-code", cancellationTokenSource.Token));
    }

    [Fact]
    public async Task GetActiveQuizForOwnerAsync_WhenCancellationIsRequested_ThrowsOperationCanceledException()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=(local);Database=QuizRepositoryTests;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        using var context = new ApplicationDbContext(options);
        var repository = new QuizRepository(context);
        using var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.GetActiveQuizForOwnerAsync("quiz-code", "user-id", cancellationTokenSource.Token));
    }

    [Fact]
    public async Task GetArchivedQuizForOwnerAsync_WhenCancellationIsRequested_ThrowsOperationCanceledException()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=(local);Database=QuizRepositoryTests;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        using var context = new ApplicationDbContext(options);
        var repository = new QuizRepository(context);
        using var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.GetArchivedQuizForOwnerAsync("quiz-code", "user-id", cancellationTokenSource.Token));
    }

    [Fact]
    public async Task GetNextQuestionDisplayOrderAsync_WhenCancellationIsRequested_ThrowsOperationCanceledException()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=(local);Database=QuizRepositoryTests;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        using var context = new ApplicationDbContext(options);
        var repository = new QuizRepository(context);
        using var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.GetNextQuestionDisplayOrderAsync("quiz-code", cancellationTokenSource.Token));
    }

    [Fact]
    public async Task GetDraftQuestionForOwnerAsync_WhenCancellationIsRequested_ThrowsOperationCanceledException()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=(local);Database=QuizRepositoryTests;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        using var context = new ApplicationDbContext(options);
        var repository = new QuizRepository(context);
        using var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.GetDraftQuestionForOwnerAsync(1, "quiz-code", "user-id", cancellationTokenSource.Token));
    }

    [Fact]
    public async Task GetQuestionForEditAsync_WhenCancellationIsRequested_ThrowsOperationCanceledException()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=(local);Database=QuizRepositoryTests;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        using var context = new ApplicationDbContext(options);
        var repository = new QuizRepository(context);
        using var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.GetQuestionForEditAsync(1, "quiz-code", "user-id", cancellationTokenSource.Token));
    }



}
