using Microsoft.EntityFrameworkCore;
using QuizApp.Infrastructure.Persistence;
using QuizApp.Infrastructure.Persistence.Repositories;

namespace QuizApp.Infrastructure.UnitTests.Persistence.Repositories;

public class QuizAttemptRepositoryTests
{
    [Fact]
    public void Constructor_WithApplicationDbContext_CreatesRepository()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=(local);Database=QuizAttemptRepositoryTests;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        using var context = new ApplicationDbContext(options);

        // Act
        var repository = new QuizAttemptRepository(context);

        // Assert
        Assert.IsType<QuizAttemptRepository>(repository);
    }


    [Fact]
    public async Task GetForTakingAsync_WhenCancellationIsRequested_ThrowsOperationCanceledException()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=(local);Database=QuizAttemptRepositoryTests;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        using var context = new ApplicationDbContext(options);
        var repository = new QuizAttemptRepository(context);
        using var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.GetForTakingAsync("attempt-code", "user-id", cancellationTokenSource.Token));
    }

    [Fact]
    public async Task GetForSubmissionAsync_WhenCancellationIsRequested_ThrowsOperationCanceledException()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=(local);Database=QuizAttemptRepositoryTests;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        using var context = new ApplicationDbContext(options);
        var repository = new QuizAttemptRepository(context);
        using var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.GetForSubmissionAsync("attempt-code", "user-id", cancellationTokenSource.Token));
    }

    [Fact]
    public async Task GetCompletedAsync_WhenCancellationIsRequested_ThrowsOperationCanceledException()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=(local);Database=QuizAttemptRepositoryTests;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        using var context = new ApplicationDbContext(options);
        var repository = new QuizAttemptRepository(context);
        using var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.GetCompletedAsync("attempt-code", "user-id", cancellationTokenSource.Token));
    }

    [Fact]
    public async Task GetHistoryAsync_WhenCancellationIsRequested_ThrowsOperationCanceledException()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=(local);Database=QuizAttemptRepositoryTests;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        using var context = new ApplicationDbContext(options);
        var repository = new QuizAttemptRepository(context);
        using var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.GetHistoryAsync("user-id", cancellationTokenSource.Token));
    }

}
