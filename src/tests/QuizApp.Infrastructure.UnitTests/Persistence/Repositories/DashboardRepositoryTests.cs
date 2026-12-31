using System.Collections;
using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using Moq;
using QuizApp.Application.DTOs.Shared;
using QuizApp.Domain.Entities;
using QuizApp.Domain.Enums;
using QuizApp.Infrastructure.Persistence;
using QuizApp.Infrastructure.Persistence.Repositories;

namespace QuizApp.Infrastructure.UnitTests.Persistence.Repositories;

public class DashboardRepositoryTests
{
    [Fact]
    public void Constructor_ValidContext_CreatesRepository()
    {
        // Arrange
        using var context = CreateContext();

        // Act
        var repository = new DashboardRepository(context);

        // Assert
        Assert.IsType<DashboardRepository>(repository);
    }

    [Fact]
    public async Task GetMyRecentAttemptsAsync_MixedAttempts_ReturnsOnlyUsersCompletedAttemptsOnOtherQuizzesInDateOrder()
    {
        // Arrange
        using var context = CreateContext();
        var ownedQuiz = CreateQuiz("Owner quiz", "owner");
        var otherQuiz = CreateQuiz("Other quiz", "other");
        var older = CreateCompletedAttempt(1, "owner", new DateTime(2025, 1, 1), 5);
        var newer = CreateCompletedAttempt(1, "owner", new DateTime(2025, 2, 1), 7);
        var selfQuizAttempt = CreateCompletedAttempt(2, "owner", new DateTime(2025, 3, 1), 9);
        var otherUserAttempt = CreateCompletedAttempt(1, "another-user", new DateTime(2025, 4, 1), 6);
        var incomplete = new QuizAttempt(1, "owner", new DateTime(2025, 4, 1), new DateTime(2025, 4, 2), 8);
        AttachQuiz(context, ownedQuiz, 1);
        AttachQuiz(context, otherQuiz, 2);
        AttachAttempt(context, older, otherQuiz);
        AttachAttempt(context, newer, otherQuiz);
        AttachAttempt(context, selfQuizAttempt, ownedQuiz);
        AttachAttempt(context, otherUserAttempt, otherQuiz);
        AttachAttempt(context, incomplete, otherQuiz);
        context.QuizAttempts = CreateDbSet(new[] { older, newer, selfQuizAttempt, otherUserAttempt, incomplete }).Object;
        var repository = new DashboardRepository(context);

        // Act
        var result = await repository.GetMyRecentAttemptsAsync("owner", 1);

        // Assert
        var attempt = Assert.Single(result);
        Assert.Equal("Other quiz", attempt.QuizTitle);
        Assert.Equal("owner", attempt.TakerUserId);
        Assert.Equal(7, attempt.MaxScore);
        Assert.Equal(new DateTime(2025, 2, 1), attempt.CompletedAt);
    }

    [Fact]
    public async Task GetQuizCountAsync_StatusFilter_ReturnsOnlyMatchingQuizzesCreatedByUser()
    {
        // Arrange
        using var context = CreateContext();
        var draftQuiz = CreateQuiz("Draft", "owner");
        var activeQuiz = CreateQuiz("Active", "owner");
        activeQuiz.Publish();
        var otherUsersQuiz = CreateQuiz("Other user's", "another-user");
        context.Quizzes = CreateDbSet(new[] { draftQuiz, activeQuiz, otherUsersQuiz }).Object;
        var repository = new DashboardRepository(context);

        // Act
        var allCount = await repository.GetQuizCountAsync("owner");
        var draftCount = await repository.GetQuizCountAsync("owner", QuizStatus.Draft);
        var archivedCount = await repository.GetQuizCountAsync("owner", QuizStatus.Archived);

        // Assert
        Assert.Equal(2, allCount);
        Assert.Equal(1, draftCount);
        Assert.Equal(0, archivedCount);
    }

    [Fact]
    public async Task GetQuizzesPagedAsync_OwnedQuizzes_ReturnsRequestedPageInCreatedDateAndIdOrder()
    {
        // Arrange
        using var context = CreateContext();
        var older = CreateQuiz("Older", "owner");
        var newestLowId = CreateQuiz("Newest low id", "owner");
        var newestHighId = CreateQuiz("Newest high id", "owner");
        var otherUsersQuiz = CreateQuiz("Other user's", "another-user");
        SetQuizValues(context, older, 1, new DateTime(2025, 1, 1));
        SetQuizValues(context, newestLowId, 2, new DateTime(2025, 3, 1));
        SetQuizValues(context, newestHighId, 3, new DateTime(2025, 3, 1));
        SetQuizValues(context, otherUsersQuiz, 4, new DateTime(2025, 4, 1));
        context.Quizzes = CreateDbSet(new[] { older, newestLowId, newestHighId, otherUsersQuiz }).Object;
        var repository = new DashboardRepository(context);

        // Act
        var result = await repository.GetQuizzesPagedAsync("owner", new PaginationRequest(2, 1));

        // Assert
        Assert.Equal(3, result.TotalCount);
        Assert.Equal(2, result.PageNumber);
        Assert.Equal(1, result.PageSize);
        var item = Assert.Single(result.Items);
        Assert.Equal("Newest low id", item.Title);
        Assert.Equal(QuizStatus.Draft, item.Status);
        Assert.Equal(0, item.QuestionCount);
        Assert.Equal(0, item.AttemptCount);
    }

    [Fact]
    public async Task GetRecentAttemptsOnMyQuizzesAsync_MixedAttempts_ReturnsCompletedOwnedQuizAttemptsInDateOrder()
    {
        // Arrange
        using var context = CreateContext();
        var ownedQuiz = CreateQuiz("Owned quiz", "owner");
        var otherQuiz = CreateQuiz("Other quiz", "another-user");
        var older = CreateCompletedAttempt(1, "taker-one", new DateTime(2025, 1, 1), 5);
        var newer = CreateCompletedAttempt(1, "taker-two", new DateTime(2025, 2, 1), 7);
        var notOwned = CreateCompletedAttempt(2, "taker-three", new DateTime(2025, 3, 1), 9);
        var incomplete = new QuizAttempt(1, "taker-four", new DateTime(2025, 4, 1), new DateTime(2025, 4, 2), 8);
        AttachQuiz(context, ownedQuiz, 1);
        AttachQuiz(context, otherQuiz, 2);
        AttachAttempt(context, older, ownedQuiz);
        AttachAttempt(context, newer, ownedQuiz);
        AttachAttempt(context, notOwned, otherQuiz);
        AttachAttempt(context, incomplete, ownedQuiz);
        context.QuizAttempts = CreateDbSet(new[] { older, newer, notOwned, incomplete }).Object;
        var repository = new DashboardRepository(context);

        // Act
        var result = await repository.GetRecentAttemptsOnMyQuizzesAsync("owner", 1);

        // Assert
        var attempt = Assert.Single(result);
        Assert.Equal("Owned quiz", attempt.QuizTitle);
        Assert.Equal("taker-two", attempt.TakerUserId);
        Assert.Equal(7, attempt.MaxScore);
        Assert.Equal(new DateTime(2025, 2, 1), attempt.CompletedAt);
    }

    [Fact]
    public async Task GetTotalAttemptsReceivedAsync_MixedQuizOwners_ReturnsAttemptsForUsersQuizzesOnly()
    {
        // Arrange
        using var context = CreateContext();
        var ownedQuiz = CreateQuiz("Owned quiz", "owner");
        var anotherUsersQuiz = CreateQuiz("Another user's quiz", "another-user");
        var ownedQuizAttempt = new QuizAttempt(1, "taker-one", new DateTime(2025, 1, 1), new DateTime(2025, 1, 2), 10);
        var secondOwnedQuizAttempt = new QuizAttempt(1, "taker-two", new DateTime(2025, 1, 3), new DateTime(2025, 1, 4), 10);
        var anotherUsersAttempt = new QuizAttempt(2, "taker-three", new DateTime(2025, 1, 5), new DateTime(2025, 1, 6), 10);
        AttachQuiz(context, ownedQuiz, 1);
        AttachQuiz(context, anotherUsersQuiz, 2);
        AttachAttempt(context, ownedQuizAttempt, ownedQuiz);
        AttachAttempt(context, secondOwnedQuizAttempt, ownedQuiz);
        AttachAttempt(context, anotherUsersAttempt, anotherUsersQuiz);
        context.QuizAttempts = CreateDbSet(new[] { ownedQuizAttempt, secondOwnedQuizAttempt, anotherUsersAttempt }).Object;
        var repository = new DashboardRepository(context);

        // Act
        var result = await repository.GetTotalAttemptsReceivedAsync("owner");

        // Assert
        Assert.Equal(2, result);
    }


    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer("Server=localhost;Database=DashboardRepositoryTests;Trusted_Connection=True;TrustServerCertificate=True")
            .Options;
        return new ApplicationDbContext(options);
    }

    private static Quiz CreateQuiz(string title, string owner)
    {
        return new Quiz(title, null, "Category", DifficultyLevel.Easy, 10, owner);
    }

    private static QuizAttempt CreateCompletedAttempt(int quizId, string userId, DateTime completedAt, int maxScore)
    {
        var attempt = new QuizAttempt(quizId, userId, completedAt.AddDays(-2), completedAt.AddDays(-1), maxScore);
        attempt.Expire(completedAt);
        return attempt;
    }

    private static void AttachQuiz(ApplicationDbContext context, Quiz quiz, int id)
    {
        var entry = context.Entry(quiz);
        entry.Property(item => item.Id).CurrentValue = id;
        context.Attach(quiz);
    }

    private static void SetQuizValues(ApplicationDbContext context, Quiz quiz, int id, DateTime createdAt)
    {
        var entry = context.Entry(quiz);
        entry.Property(item => item.Id).CurrentValue = id;
        entry.Property(item => item.CreatedAt).CurrentValue = createdAt;
    }

    private static void AttachAttempt(ApplicationDbContext context, QuizAttempt attempt, Quiz quiz)
    {
        context.Attach(attempt);
        context.Entry(attempt).Reference(item => item.Quiz).CurrentValue = quiz;
    }

    private static Mock<DbSet<TEntity>> CreateDbSet<TEntity>(IEnumerable<TEntity> entities)
        where TEntity : class
    {
        var query = new TestAsyncEnumerable<TEntity>(entities);
        var queryable = (IQueryable<TEntity>)query;
        var mockSet = new Mock<DbSet<TEntity>>();
        mockSet.As<IQueryable<TEntity>>().Setup(item => item.Provider).Returns(queryable.Provider);
        mockSet.As<IQueryable<TEntity>>().Setup(item => item.Expression).Returns(queryable.Expression);
        mockSet.As<IQueryable<TEntity>>().Setup(item => item.ElementType).Returns(queryable.ElementType);
        mockSet.As<IQueryable<TEntity>>().Setup(item => item.GetEnumerator()).Returns(() => queryable.GetEnumerator());
        mockSet.As<IAsyncEnumerable<TEntity>>().Setup(item => item.GetAsyncEnumerator(It.IsAny<CancellationToken>()))
            .Returns((CancellationToken cancellationToken) => query.GetAsyncEnumerator(cancellationToken));
        return mockSet;
    }

    private sealed class TestAsyncEnumerable<TEntity> : EnumerableQuery<TEntity>, IAsyncEnumerable<TEntity>, IQueryable<TEntity>
    {
        public TestAsyncEnumerable(IEnumerable<TEntity> entities) : base(entities)
        {
        }

        public TestAsyncEnumerable(Expression expression) : base(expression)
        {
        }

        public IAsyncEnumerator<TEntity> GetAsyncEnumerator(CancellationToken cancellationToken = default)
        {
            return new TestAsyncEnumerator<TEntity>(this.AsEnumerable().GetEnumerator());
        }

        IQueryProvider IQueryable.Provider => new TestAsyncQueryProvider<TEntity>(this);
    }

    private sealed class TestAsyncEnumerator<TEntity> : IAsyncEnumerator<TEntity>
    {
        private readonly IEnumerator<TEntity> _inner;

        public TestAsyncEnumerator(IEnumerator<TEntity> inner)
        {
            _inner = inner;
        }

        public TEntity Current => _inner.Current;

        public ValueTask<bool> MoveNextAsync()
        {
            return new ValueTask<bool>(_inner.MoveNext());
        }

        public ValueTask DisposeAsync()
        {
            _inner.Dispose();
            return ValueTask.CompletedTask;
        }
    }

    private sealed class TestAsyncQueryProvider<TEntity> : IAsyncQueryProvider
    {
        private readonly IQueryProvider _inner;

        public TestAsyncQueryProvider(IQueryProvider inner)
        {
            _inner = inner;
        }

        public IQueryable CreateQuery(Expression expression)
        {
            throw new NotSupportedException("The test query provider requires a generic query expression.");
        }

        public IQueryable<TElement> CreateQuery<TElement>(Expression expression)
        {
            return new TestAsyncEnumerable<TElement>(expression);
        }

        public object? Execute(Expression expression)
        {
            return _inner.Execute(expression);
        }

        public TResult Execute<TResult>(Expression expression)
        {
            return _inner.Execute<TResult>(expression);
        }

        public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken = default)
        {
            if (typeof(TResult) != typeof(Task<int>))
            {
                throw new NotSupportedException($"Async result type {typeof(TResult)} is not supported by the test query provider.");
            }

            var result = _inner.Execute<int>(expression);
            return (TResult)(object)Task.FromResult(result);
        }
    }
}
