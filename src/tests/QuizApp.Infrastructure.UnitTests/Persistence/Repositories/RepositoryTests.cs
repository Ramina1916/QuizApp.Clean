using Microsoft.EntityFrameworkCore;
using QuizApp.Domain.Entities;
using QuizApp.Domain.Enums;
using QuizApp.Infrastructure.Persistence;
using QuizApp.Infrastructure.Persistence.Repositories;

namespace QuizApp.Infrastructure.UnitTests.Persistence.Repositories;

public class RepositoryTests
{
    [Fact]
    public void Constructor_WithApplicationDbContext_CreatesRepository()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=(local);Database=RepositoryTests;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        using var context = new ApplicationDbContext(options);

        // Act
        var repository = new Repository<Quiz>(context);

        // Assert
        Assert.IsType<Repository<Quiz>>(repository);
    }


    [Fact]
    public void GetAll_WhenCalled_ReturnsContextEntitySet()
    {
        // Arrange
        using var context = CreateContext();
        var repository = new Repository<Quiz>(context);

        // Act
        var quizzes = repository.GetAll();

        // Assert
        Assert.Same(context.Quizzes, quizzes);
    }

    [Fact]
    public async Task GetByIdAsync_WhenEntityIsTracked_ReturnsMatchingEntity()
    {
        // Arrange
        using var context = CreateContext();
        var repository = new Repository<Quiz>(context);
        var quiz = new Quiz("Test quiz", null, "Testing", DifficultyLevel.Easy, 10, "user-id");
        context.Entry(quiz).Property(nameof(Quiz.Id)).CurrentValue = 42;
        context.Quizzes.Add(quiz);

        // Act
        var result = await repository.GetByIdAsync(42);

        // Assert
        Assert.Same(quiz, result);
    }

    [Fact]
    public async Task GetByIdAsync_WhenCancellationIsRequested_ThrowsOperationCanceledException()
    {
        // Arrange
        using var context = CreateContext();
        var repository = new Repository<Quiz>(context);
        using var cancellationTokenSource = new CancellationTokenSource();
        cancellationTokenSource.Cancel();

        // Act & Assert
        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            repository.GetByIdAsync(42, cancellationTokenSource.Token));
    }

    [Fact]
    public void Add_WhenEntityIsProvided_TracksEntityAsAdded()
    {
        // Arrange
        using var context = CreateContext();
        var repository = new Repository<Quiz>(context);
        var quiz = new Quiz("Test quiz", null, "Testing", DifficultyLevel.Easy, 10, "user-id");

        // Act
        repository.Add(quiz);

        // Assert
        Assert.Equal(EntityState.Added, context.Entry(quiz).State);
    }

    [Fact]
    public void Remove_WhenEntityIsTracked_TracksEntityAsDeleted()
    {
        // Arrange
        using var context = CreateContext();
        var repository = new Repository<Quiz>(context);
        var quiz = new Quiz("Test quiz", null, "Testing", DifficultyLevel.Easy, 10, "user-id");
        context.Entry(quiz).Property(nameof(Quiz.Id)).CurrentValue = 24;
        context.Quizzes.Add(quiz);
        context.Entry(quiz).State = EntityState.Unchanged;

        // Act
        repository.Remove(quiz);

        // Assert
        Assert.Equal(EntityState.Deleted, context.Entry(quiz).State);
    }

    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer($"Server=(local);Database=RepositoryTests_{Guid.NewGuid()};Trusted_Connection=True;TrustServerCertificate=True")
            .Options;

        return new ApplicationDbContext(options);
    }

}
