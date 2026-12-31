using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Query;

using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Moq;
using QuizApp.Infrastructure.Identity;
using QuizApp.Infrastructure.Services;

namespace QuizApp.Infrastructure.UnitTests.Services;

public class UserServiceTests
{
    [Fact]
    public void UserService_ValidUserManager_CanBeConstructed()
    {
        // Arrange
        var userManager = CreateUserManager();

        // Act
        var service = new UserService(userManager.Object);

        // Assert
        Assert.NotNull(service);
    }

    [Fact]
    public async Task GetNamesByIdsAsync_SelectedIds_ReturnsMatchingNamesAndFallback()
    {
        // Arrange
        var users = new[]
        {
            new ApplicationUser { Id = "user-1", UserName = "Jordan" },
            new ApplicationUser { Id = "user-2", UserName = null },
            new ApplicationUser { Id = "user-3", UserName = "Not requested" }
        };
        var userManager = CreateUserManager();
        userManager.SetupGet(manager => manager.Users).Returns(CreateAsyncQueryable(users));
        var service = new UserService(userManager.Object);
        var requestedIds = new[] { "user-1", "user-2", "missing-user" };

        // Act
        var result = await service.GetNamesByIdsAsync(requestedIds);

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal("Jordan", result["user-1"]);
        Assert.Equal("Unknown User", result["user-2"]);
        Assert.DoesNotContain("user-3", result.Keys);
        userManager.VerifyGet(manager => manager.Users, Times.Once);
    }

    [Fact]
    public async Task GetNamesByIdsAsync_NoMatchingIds_ReturnsEmptyDictionary()
    {
        // Arrange
        var users = new[] { new ApplicationUser { Id = "user-1", UserName = "Jordan" } };
        var userManager = CreateUserManager();
        userManager.SetupGet(manager => manager.Users).Returns(CreateAsyncQueryable(users));
        var service = new UserService(userManager.Object);

        // Act
        var result = await service.GetNamesByIdsAsync(new[] { "missing-user" });

        // Assert
        Assert.Empty(result);
        userManager.VerifyGet(manager => manager.Users, Times.Once);
    }

    private static IQueryable<ApplicationUser> CreateAsyncQueryable(IEnumerable<ApplicationUser> users)
    {
        return new TestAsyncEnumerable<ApplicationUser>(users);
    }

    private sealed class TestAsyncEnumerable<T> : EnumerableQuery<T>, IAsyncEnumerable<T>, IQueryable<T>
    {
        public TestAsyncEnumerable(IEnumerable<T> enumerable) : base(enumerable)
        {
        }

        public TestAsyncEnumerable(Expression expression) : base(expression)
        {
        }

        IQueryProvider IQueryable.Provider => new TestAsyncQueryProvider<T>(this);

        public IAsyncEnumerator<T> GetAsyncEnumerator(CancellationToken cancellationToken = default)
        {
            return new TestAsyncEnumerator<T>(this.AsEnumerable().GetEnumerator());
        }
    }

    private sealed class TestAsyncQueryProvider<T> : IAsyncQueryProvider
    {
        private readonly IQueryProvider _innerQueryProvider;

        public TestAsyncQueryProvider(IQueryProvider innerQueryProvider)
        {
            _innerQueryProvider = innerQueryProvider;
        }

        public IQueryable CreateQuery(Expression expression)
        {
            return new TestAsyncEnumerable<T>(expression);
        }

        public IQueryable<TElement> CreateQuery<TElement>(Expression expression)
        {
            return new TestAsyncEnumerable<TElement>(expression);
        }

        public object? Execute(Expression expression)
        {
            return _innerQueryProvider.Execute(expression);
        }

        public TResult Execute<TResult>(Expression expression)
        {
            return _innerQueryProvider.Execute<TResult>(expression);
        }

        public TResult ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException("Asynchronous execution is performed by the query's async enumerator.");
        }
    }

    private sealed class TestAsyncEnumerator<T> : IAsyncEnumerator<T>
    {
        private readonly IEnumerator<T> _innerEnumerator;

        public TestAsyncEnumerator(IEnumerator<T> innerEnumerator)
        {
            _innerEnumerator = innerEnumerator;
        }

        public T Current => _innerEnumerator.Current;

        public ValueTask<bool> MoveNextAsync()
        {
            return ValueTask.FromResult(_innerEnumerator.MoveNext());
        }

        public ValueTask DisposeAsync()
        {
            _innerEnumerator.Dispose();
            return ValueTask.CompletedTask;
        }
    }


    private static Mock<UserManager<ApplicationUser>> CreateUserManager()
    {
        var store = new Mock<IUserStore<ApplicationUser>>();
        return new Mock<UserManager<ApplicationUser>>(
            MockBehavior.Loose,
            store.Object,
            Options.Create(new IdentityOptions()),
            null!,
            Array.Empty<IUserValidator<ApplicationUser>>(),
            Array.Empty<IPasswordValidator<ApplicationUser>>(),
            null!,
            null!,
            null!,
            null!);
    }
}
