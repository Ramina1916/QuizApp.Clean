using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using Moq;
using QuizApp.Application.DI;
using QuizApp.Application.DTOs.Quiz;
using QuizApp.Application.Interfaces;
using QuizApp.Application.Services;
using QuizApp.Application.Validators;
using System.Collections.Generic;

namespace QuizApp.Application.UnitTests.DI;

public class AppServiceCollectionExtensionsTests
{
    [Fact]
    public void AddApplicationServices_ApplicationServicesAdded_RegistersScopedServiceMappings()
    {
        // Arrange
        var serviceCollection = new Mock<IServiceCollection>();
        var descriptors = new List<ServiceDescriptor>();
        serviceCollection.Setup(services => services.Add(It.IsAny<ServiceDescriptor>()))
            .Callback<ServiceDescriptor>(descriptors.Add);
        serviceCollection.Setup(services => services.GetEnumerator())
            .Returns(() => descriptors.GetEnumerator());
        var services = serviceCollection.Object;

        // Act
        var result = services.AddApplicationServices();

        // Assert
        Assert.Same(services, result);
        Assert.Contains(descriptors, descriptor =>
            descriptor.ServiceType == typeof(IQuizService)
            && descriptor.ImplementationType == typeof(QuizService)
            && descriptor.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(descriptors, descriptor =>
            descriptor.ServiceType == typeof(IQuizAttemptService)
            && descriptor.ImplementationType == typeof(QuizAttemptService)
            && descriptor.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(descriptors, descriptor =>
            descriptor.ServiceType == typeof(IQuizGradingService)
            && descriptor.ImplementationType == typeof(QuizGradingService)
            && descriptor.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(descriptors, descriptor =>
            descriptor.ServiceType == typeof(IDashboardService)
            && descriptor.ImplementationType == typeof(DashboardService)
            && descriptor.Lifetime == ServiceLifetime.Scoped);
        Assert.Contains(descriptors, descriptor =>
            descriptor.ServiceType == typeof(IValidator<CreateQuestionDto>)
            && descriptor.ImplementationType == typeof(CreateQuestionDtoValidator));
    }

}
