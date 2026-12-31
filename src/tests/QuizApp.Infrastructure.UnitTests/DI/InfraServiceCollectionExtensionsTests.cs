using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using QuizApp.Application.Interfaces;
using QuizApp.Application.Interfaces.Auth;
using QuizApp.Infrastructure.DI;
using QuizApp.Infrastructure.Identity;
using QuizApp.Infrastructure.Persistence;
using QuizApp.Infrastructure.Persistence.Repositories;
using QuizApp.Infrastructure.Services;

namespace QuizApp.Infrastructure.UnitTests.DI;

public class InfraServiceCollectionExtensionsTests
{
    [Fact]
    public void AddInfrastructureServices_MissingConnectionString_ThrowsWithoutRegisteringServices()
    {
        // Arrange
        IConfiguration configuration = new ConfigurationBuilder().Build();
        var services = new ServiceCollection();

        // Act
        var exception = Assert.Throws<InvalidOperationException>(
            () => services.AddInfrastructureServices(configuration));

        // Assert
        Assert.Equal(
            "Connection string 'DefaultConnection' not found. Set it via User Secrets (Development) or the environment variable ConnectionStrings__DefaultConnection (Production).",
            exception.Message);
        Assert.Empty(services);
    }

    [Fact]
    public void AddInfrastructureServices_ConnectionStringConfigured_RegistersServicesAndIdentityOptions()
    {
        // Arrange
        const string connectionString = "Server=(local);Database=QuizAppTests;Trusted_Connection=True;TrustServerCertificate=True";
        IConfiguration configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = connectionString,
            })
            .Build();
        var services = new ServiceCollection();

        // Act
        var returnedServices = services.AddInfrastructureServices(configuration);

        // Assert
        Assert.Same(services, returnedServices);

        var expectedRegistrations = new (Type ServiceType, Type ImplementationType)[]
        {
            (typeof(IRepository<>), typeof(Repository<>)),
            (typeof(IQuizRepository), typeof(QuizRepository)),
            (typeof(IQuizAttemptRepository), typeof(QuizAttemptRepository)),
            (typeof(IUserService), typeof(UserService)),
            (typeof(IDashboardRepository), typeof(DashboardRepository)),
            (typeof(IUnitOfWork), typeof(UnitOfWork)),
            (typeof(IAuthService), typeof(AuthService)),
        };

        foreach (var expectedRegistration in expectedRegistrations)
        {
            var descriptor = Assert.Single(
                services,
                service => service.ServiceType == expectedRegistration.ServiceType);
            Assert.Equal(expectedRegistration.ImplementationType, descriptor.ImplementationType);
            Assert.Equal(ServiceLifetime.Scoped, descriptor.Lifetime);
        }

        using var serviceProvider = services.BuildServiceProvider();
        var identityOptions = serviceProvider.GetRequiredService<IOptions<IdentityOptions>>().Value;
        Assert.Equal(8, identityOptions.Password.RequiredLength);
        Assert.True(identityOptions.Password.RequireDigit);
        Assert.True(identityOptions.Password.RequireLowercase);
        Assert.True(identityOptions.Password.RequireUppercase);
        Assert.True(identityOptions.Password.RequireNonAlphanumeric);
        Assert.Equal(TimeSpan.FromMinutes(15), identityOptions.Lockout.DefaultLockoutTimeSpan);
        Assert.Equal(5, identityOptions.Lockout.MaxFailedAccessAttempts);
        Assert.True(identityOptions.Lockout.AllowedForNewUsers);
        Assert.False(identityOptions.SignIn.RequireConfirmedAccount);
        Assert.True(identityOptions.User.RequireUniqueEmail);

        using var dbContext = serviceProvider.GetRequiredService<ApplicationDbContext>();
        Assert.Equal("Microsoft.EntityFrameworkCore.SqlServer", dbContext.Database.ProviderName);
        Assert.Equal("QuizAppTests", dbContext.Database.GetDbConnection().Database);
        Assert.Equal("(local)", dbContext.Database.GetDbConnection().DataSource);
    }
}
