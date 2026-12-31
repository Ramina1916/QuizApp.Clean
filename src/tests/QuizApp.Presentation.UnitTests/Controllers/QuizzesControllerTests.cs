using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using QuizApp.Application.DTOs.Attempt;
using QuizApp.Application.DTOs.Quiz;
using QuizApp.Application.Interfaces;
using QuizApp.Domain.Enums;
using QuizApp.Domain.Exceptions;
using QuizApp.Presentation.Controllers;

namespace QuizApp.Presentation.UnitTests.Controllers;

public class QuizzesControllerTests
{
    [Fact]
    public async Task Index_WhenQuizzesAreAvailable_ReturnsViewWithQuizzes()
    {
        // Arrange
        var quizzes = new List<QuizSummaryDto>
        {
            new("quiz-1", "First quiz", "Description", "General", DifficultyLevel.Easy, 15, 4)
        };
        var quizService = new Mock<IQuizService>();
        quizService.Setup(service => service.GetActiveQuizzesAsync()).ReturnsAsync(quizzes);
        var quizAttemptService = new Mock<IQuizAttemptService>();
        var controller = new QuizzesController(quizService.Object, quizAttemptService.Object);

        // Act
        var result = await controller.Index();

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Same(quizzes, viewResult.Model);
        quizService.Verify(service => service.GetActiveQuizzesAsync(), Times.Once);
    }

    [Fact]
    public async Task Details_WhenQuizDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        const string publicCode = "missing-quiz";
        const string userId = "user-42";
        var quizService = new Mock<IQuizService>();
        quizService.Setup(service => service.GetQuizDetailsAsync(publicCode, userId))
            .ReturnsAsync((QuizDetailsDto?)null);
        var quizAttemptService = new Mock<IQuizAttemptService>();
        var controller = CreateController(quizService, quizAttemptService, userId);

        // Act
        var result = await controller.Details(publicCode, "old-slug");

        // Assert
        Assert.IsType<NotFoundResult>(result);
        quizService.Verify(service => service.GetQuizDetailsAsync(publicCode, userId), Times.Once);
    }

    [Fact]
    public async Task Details_WhenSlugDoesNotMatchTitle_ReturnsPermanentRedirectToCanonicalSlug()
    {
        // Arrange
        const string publicCode = "quiz-42";
        const string userId = "user-42";
        var quizDetails = CreateQuizDetails("A Useful Quiz");
        var quizService = new Mock<IQuizService>();
        quizService.Setup(service => service.GetQuizDetailsAsync(publicCode, userId))
            .ReturnsAsync(quizDetails);
        var quizAttemptService = new Mock<IQuizAttemptService>();
        var controller = CreateController(quizService, quizAttemptService, userId);

        // Act
        var result = await controller.Details(publicCode, "incorrect-slug");

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.True(redirectResult.Permanent);
        Assert.Equal(nameof(QuizzesController.Details), redirectResult.ActionName);
        Assert.Equal(publicCode, redirectResult.RouteValues!["publicCode"]);
        Assert.Equal("a-useful-quiz", redirectResult.RouteValues["slug"]);
        quizService.Verify(service => service.GetQuizDetailsAsync(publicCode, userId), Times.Once);
    }

    [Fact]
    public async Task Details_WhenSlugMatchesIgnoringCase_ReturnsQuizView()
    {
        // Arrange
        const string publicCode = "quiz-42";
        const string userId = "user-42";
        var quizDetails = CreateQuizDetails("A Useful Quiz");
        var quizService = new Mock<IQuizService>();
        quizService.Setup(service => service.GetQuizDetailsAsync(publicCode, userId))
            .ReturnsAsync(quizDetails);
        var quizAttemptService = new Mock<IQuizAttemptService>();
        var controller = CreateController(quizService, quizAttemptService, userId);

        // Act
        var result = await controller.Details(publicCode, "A-Useful-Quiz");

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Same(quizDetails, viewResult.Model);
        quizService.Verify(service => service.GetQuizDetailsAsync(publicCode, userId), Times.Once);
    }

    [Fact]
    public async Task Start_WhenAttemptStarts_ReturnsRedirectToTake()
    {
        // Arrange
        const string publicCode = "quiz-42";
        const string attemptCode = "attempt-93";
        const string userId = "user-42";
        var quizService = new Mock<IQuizService>();
        var quizAttemptService = new Mock<IQuizAttemptService>();
        quizAttemptService.Setup(service => service.StartAttemptAsync(publicCode, userId))
            .ReturnsAsync(attemptCode);
        var controller = CreateController(quizService, quizAttemptService, userId);

        // Act
        var result = await controller.Start(publicCode);

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(QuizzesController.Take), redirectResult.ActionName);
        Assert.Equal(publicCode, redirectResult.RouteValues!["publicCode"]);
        Assert.Equal(attemptCode, redirectResult.RouteValues["attemptCode"]);
        quizAttemptService.Verify(service => service.StartAttemptAsync(publicCode, userId), Times.Once);
    }

    [Fact]
    public async Task Take_WhenAttemptDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        const string publicCode = "quiz-42";
        const string attemptCode = "missing-attempt";
        const string userId = "user-42";
        var quizService = new Mock<IQuizService>();
        var quizAttemptService = new Mock<IQuizAttemptService>();
        quizAttemptService.Setup(service => service.GetTakeQuizAsync(attemptCode, userId))
            .ReturnsAsync((TakeQuizDto?)null);
        var controller = CreateController(quizService, quizAttemptService, userId);

        // Act
        var result = await controller.Take(publicCode, attemptCode);

        // Assert
        Assert.IsType<NotFoundResult>(result);
        quizAttemptService.Verify(service => service.GetTakeQuizAsync(attemptCode, userId), Times.Once);
    }

    [Fact]
    public async Task Take_WhenAttemptExists_ReturnsTakeQuizView()
    {
        // Arrange
        const string publicCode = "quiz-42";
        const string attemptCode = "attempt-93";
        const string userId = "user-42";
        var takeQuiz = new TakeQuizDto(attemptCode, publicCode, "A Useful Quiz", 20, DateTime.UtcNow.AddMinutes(20), []);
        var quizService = new Mock<IQuizService>();
        var quizAttemptService = new Mock<IQuizAttemptService>();
        quizAttemptService.Setup(service => service.GetTakeQuizAsync(attemptCode, userId))
            .ReturnsAsync(takeQuiz);
        var controller = CreateController(quizService, quizAttemptService, userId);

        // Act
        var result = await controller.Take(publicCode, attemptCode);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Same(takeQuiz, viewResult.Model);
        quizAttemptService.Verify(service => service.GetTakeQuizAsync(attemptCode, userId), Times.Once);
    }

    private static QuizDetailsDto CreateQuizDetails(string title) =>
        new("quiz-42", title, "Description", "General", DifficultyLevel.Medium, QuizStatus.Active, 20, false, []);

    private static QuizzesController CreateController(
        Mock<IQuizService> quizService,
        Mock<IQuizAttemptService> quizAttemptService,
        string userId)
    {
        var controller = new QuizzesController(quizService.Object, quizAttemptService.Object);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(
                    [new Claim(ClaimTypes.NameIdentifier, userId)], "Test"))
            }
        };

        return controller;
    }

    [Fact]
    public async Task Submit_WhenSubmissionSucceeds_RedirectsToResultsWithSubmittedAttemptCode()
    {
        // Arrange
        const string publicCode = "quiz-42";
        const string attemptCode = "attempt-93";
        const string submittedAttemptCode = "attempt-94";
        const string userId = "user-42";
        var submissions = new List<SubmittedAnswerDto>();
        var model = new SubmitQuizDto(submissions);
        var quizService = new Mock<IQuizService>();
        var quizAttemptService = new Mock<IQuizAttemptService>();
        quizAttemptService.Setup(service => service.SubmitAsync(attemptCode, userId, submissions))
            .ReturnsAsync(submittedAttemptCode);
        var controller = CreateController(quizService, quizAttemptService, userId);

        // Act
        var result = await controller.Submit(publicCode, attemptCode, model);

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(QuizzesController.Results), redirectResult.ActionName);
        Assert.Equal(publicCode, redirectResult.RouteValues!["publicCode"]);
        Assert.Equal(submittedAttemptCode, redirectResult.RouteValues["attemptCode"]);
        quizAttemptService.Verify(service => service.SubmitAsync(attemptCode, userId, submissions), Times.Once);
    }

    [Fact]
    public async Task Results_WhenAttemptDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        const string attemptCode = "missing-attempt";
        const string userId = "user-42";
        var quizService = new Mock<IQuizService>();
        var quizAttemptService = new Mock<IQuizAttemptService>();
        quizAttemptService.Setup(service => service.GetResultAsync(attemptCode, userId))
            .ReturnsAsync((QuizResultDto?)null);
        var controller = CreateController(quizService, quizAttemptService, userId);

        // Act
        var result = await controller.Results("quiz-42", attemptCode);

        // Assert
        Assert.IsType<NotFoundResult>(result);
        quizAttemptService.Verify(service => service.GetResultAsync(attemptCode, userId), Times.Once);
    }

    [Fact]
    public async Task Results_WhenAttemptExists_ReturnsResultView()
    {
        // Arrange
        const string attemptCode = "attempt-93";
        const string userId = "user-42";
        var quizResult = new QuizResultDto(attemptCode, "quiz-42", "A Useful Quiz", 8, 10, DateTime.UtcNow, []);
        var quizService = new Mock<IQuizService>();
        var quizAttemptService = new Mock<IQuizAttemptService>();
        quizAttemptService.Setup(service => service.GetResultAsync(attemptCode, userId))
            .ReturnsAsync(quizResult);
        var controller = CreateController(quizService, quizAttemptService, userId);

        // Act
        var result = await controller.Results("quiz-42", attemptCode);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Same(quizResult, viewResult.Model);
        quizAttemptService.Verify(service => service.GetResultAsync(attemptCode, userId), Times.Once);
    }

    [Fact]
    public async Task History_WhenHistoryIsAvailable_ReturnsViewWithHistory()
    {
        // Arrange
        const string userId = "user-42";
        var history = new List<AttemptSummaryDto>
        {
            new("attempt-93", "quiz-42", "A Useful Quiz", 8, 10, DateTime.UtcNow)
        };
        var quizService = new Mock<IQuizService>();
        var quizAttemptService = new Mock<IQuizAttemptService>();
        quizAttemptService.Setup(service => service.GetHistoryAsync(userId)).ReturnsAsync(history);
        var controller = CreateController(quizService, quizAttemptService, userId);

        // Act
        var result = await controller.History();

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Same(history, viewResult.Model);
        quizAttemptService.Verify(service => service.GetHistoryAsync(userId), Times.Once);
    }

    [Fact]
    public void Create_WhenRequested_ReturnsView()
    {
        // Arrange
        var quizService = new Mock<IQuizService>();
        var quizAttemptService = new Mock<IQuizAttemptService>();
        var controller = CreateController(quizService, quizAttemptService, "user-42");

        // Act
        var result = controller.Create();

        // Assert
        Assert.IsType<ViewResult>(result);
    }

    [Fact]
    public async Task Create_WhenModelStateIsInvalid_ReturnsViewWithoutCreatingQuiz()
    {
        // Arrange
        const string userId = "user-42";
        var model = new CreateQuizDto("A Useful Quiz", "Description", "General", DifficultyLevel.Easy, 10);
        var quizService = new Mock<IQuizService>();
        var quizAttemptService = new Mock<IQuizAttemptService>();
        var controller = CreateController(quizService, quizAttemptService, userId);
        controller.ModelState.AddModelError("Title", "Title is required.");

        // Act
        var result = await controller.Create(model);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Same(model, viewResult.Model);
        quizService.Verify(service => service.CreateQuizAsync(It.IsAny<CreateQuizDto>(), It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task Create_WhenModelStateIsValid_CreatesQuizAndRedirectsToDetails()
    {
        // Arrange
        const string publicCode = "quiz-42";
        const string userId = "user-42";
        var model = new CreateQuizDto("A Useful Quiz", "Description", "General", DifficultyLevel.Easy, 10);
        var quizService = new Mock<IQuizService>();
        quizService.Setup(service => service.CreateQuizAsync(model, userId)).ReturnsAsync(publicCode);
        var quizAttemptService = new Mock<IQuizAttemptService>();
        var controller = CreateController(quizService, quizAttemptService, userId);

        // Act
        var result = await controller.Create(model);

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(QuizzesController.Details), redirectResult.ActionName);
        Assert.Equal(publicCode, redirectResult.RouteValues!["publicCode"]);
        quizService.Verify(service => service.CreateQuizAsync(model, userId), Times.Once);
    }

    [Fact]
    public void AddQuestion_Get_ReturnsViewWithDefaultQuestionAndPublicCode()
    {
        // Arrange
        const string publicCode = "quiz-42";
        var quizService = new Mock<IQuizService>();
        var quizAttemptService = new Mock<IQuizAttemptService>();
        var controller = CreateController(quizService, quizAttemptService, "user-42");

        // Act
        var result = controller.AddQuestion(publicCode);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<CreateQuestionDto>(viewResult.Model);
        Assert.Equal(string.Empty, model.Text);
        Assert.Equal(QuestionType.MultipleChoice, model.QuestionType);
        Assert.Equal(1, model.Points);
        Assert.Collection(
            model.Options,
            option =>
            {
                Assert.Equal(string.Empty, option.Text);
                Assert.False(option.IsCorrect);
            },
            option =>
            {
                Assert.Equal(string.Empty, option.Text);
                Assert.False(option.IsCorrect);
            });
        Assert.Equal(publicCode, controller.ViewBag.PublicCode);
    }

    [Fact]
    public async Task AddQuestion_Post_WhenModelStateIsInvalid_ReturnsQuestionViewWithoutCallingService()
    {
        // Arrange
        const string publicCode = "quiz-42";
        const string userId = "user-42";
        var question = new CreateQuestionDto("Question?", QuestionType.MultipleChoice, 2, []);
        var quizService = new Mock<IQuizService>();
        var quizAttemptService = new Mock<IQuizAttemptService>();
        var controller = CreateController(quizService, quizAttemptService, userId);
        controller.ModelState.AddModelError("Text", "Text is required.");

        // Act
        var result = await controller.AddQuestion(publicCode, question);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Same(question, viewResult.Model);
        Assert.Equal(publicCode, controller.ViewBag.PublicCode);
        quizService.Verify(service => service.AddQuestionAsync(
            It.IsAny<string>(), It.IsAny<string>(), It.IsAny<CreateQuestionDto>()), Times.Never);
    }

    [Fact]
    public async Task AddQuestion_Post_WhenModelStateIsValid_AddsQuestionAndRedirectsToDetails()
    {
        // Arrange
        const string publicCode = "quiz-42";
        const string userId = "user-42";
        var question = new CreateQuestionDto(
            "Question?",
            QuestionType.MultipleChoice,
            2,
            [new OptionSlotDto("Answer", true), new OptionSlotDto("Other", false)]);
        var quizService = new Mock<IQuizService>();
        quizService.Setup(service => service.AddQuestionAsync(publicCode, userId, question))
            .Returns(Task.CompletedTask);
        var quizAttemptService = new Mock<IQuizAttemptService>();
        var controller = CreateController(quizService, quizAttemptService, userId);

        // Act
        var result = await controller.AddQuestion(publicCode, question);

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(QuizzesController.Details), redirectResult.ActionName);
        Assert.Equal(publicCode, redirectResult.RouteValues!["publicCode"]);
        quizService.Verify(service => service.AddQuestionAsync(publicCode, userId, question), Times.Once);
    }

    [Fact]
    public async Task AddQuestion_Post_WhenServiceThrowsDomainException_ReturnsQuestionViewWithModelError()
    {
        // Arrange
        const string publicCode = "quiz-42";
        const string userId = "user-42";
        const string errorMessage = "Question configuration is invalid.";
        var question = new CreateQuestionDto("Question?", QuestionType.MultipleChoice, 2, []);
        var quizService = new Mock<IQuizService>();
        quizService.Setup(service => service.AddQuestionAsync(publicCode, userId, question))
            .ThrowsAsync(new InvalidQuestionConfigurationException(errorMessage));
        var quizAttemptService = new Mock<IQuizAttemptService>();
        var controller = CreateController(quizService, quizAttemptService, userId);

        // Act
        var result = await controller.AddQuestion(publicCode, question);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Same(question, viewResult.Model);
        Assert.Equal(publicCode, controller.ViewBag.PublicCode);
        Assert.Equal(errorMessage, Assert.Single(controller.ModelState[string.Empty]!.Errors).ErrorMessage);
        quizService.Verify(service => service.AddQuestionAsync(publicCode, userId, question), Times.Once);
    }

    [Fact]
    public async Task RemoveQuestion_WhenCalled_RemovesQuestionAndRedirectsToDetails()
    {
        // Arrange
        const int questionId = 17;
        const string publicCode = "quiz-42";
        const string userId = "user-42";
        var quizService = new Mock<IQuizService>();
        quizService.Setup(service => service.RemoveQuestionAsync(questionId, publicCode, userId))
            .ReturnsAsync("quiz-42");
        var quizAttemptService = new Mock<IQuizAttemptService>();
        var controller = CreateController(quizService, quizAttemptService, userId);

        // Act
        var result = await controller.RemoveQuestion(questionId, publicCode);

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(QuizzesController.Details), redirectResult.ActionName);
        Assert.Equal(publicCode, redirectResult.RouteValues!["publicCode"]);
        quizService.Verify(service => service.RemoveQuestionAsync(questionId, publicCode, userId), Times.Once);
    }

    [Fact]
    public async Task RemoveQuiz_WhenCalled_RemovesQuizAndRedirectsToIndex()
    {
        // Arrange
        const string publicCode = "quiz-42";
        const string userId = "user-42";
        var quizService = new Mock<IQuizService>();
        quizService.Setup(service => service.RemoveQuizAsync(publicCode, userId)).Returns(Task.CompletedTask);
        var quizAttemptService = new Mock<IQuizAttemptService>();
        var controller = CreateController(quizService, quizAttemptService, userId);

        // Act
        var result = await controller.RemoveQuiz(publicCode);

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(QuizzesController.Index), redirectResult.ActionName);
        quizService.Verify(service => service.RemoveQuizAsync(publicCode, userId), Times.Once);
    }

    [Fact]
    public async Task Publish_WhenCalled_PublishesQuizAndRedirectsToDetails()
    {
        // Arrange
        const string publicCode = "quiz-42";
        const string userId = "user-42";
        var quizService = new Mock<IQuizService>();
        quizService.Setup(service => service.PublishAsync(publicCode, userId)).Returns(Task.CompletedTask);
        var quizAttemptService = new Mock<IQuizAttemptService>();
        var controller = CreateController(quizService, quizAttemptService, userId);

        // Act
        var result = await controller.Publish(publicCode);

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(QuizzesController.Details), redirectResult.ActionName);
        Assert.Equal(publicCode, redirectResult.RouteValues!["publicCode"]);
        quizService.Verify(service => service.PublishAsync(publicCode, userId), Times.Once);
    }

    [Fact]
    public async Task Archive_WhenCalled_ArchivesQuizAndRedirectsToDashboard()
    {
        // Arrange
        const string publicCode = "quiz-42";
        const string userId = "user-42";
        var quizService = new Mock<IQuizService>();
        quizService.Setup(service => service.ArchiveAsync(publicCode, userId)).Returns(Task.CompletedTask);
        var quizAttemptService = new Mock<IQuizAttemptService>();
        var controller = CreateController(quizService, quizAttemptService, userId);

        // Act
        var result = await controller.Archive(publicCode);

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirectResult.ActionName);
        Assert.Equal("Dashboard", redirectResult.ControllerName);
        quizService.Verify(service => service.ArchiveAsync(publicCode, userId), Times.Once);
    }

    [Fact]
    public async Task Reopen_WhenCalled_ReopensQuizAndRedirectsToDashboard()
    {
        // Arrange
        const string publicCode = "quiz-42";
        const string userId = "user-42";
        var quizService = new Mock<IQuizService>();
        quizService.Setup(service => service.ReopenAsync(publicCode, userId)).Returns(Task.CompletedTask);
        var quizAttemptService = new Mock<IQuizAttemptService>();
        var controller = CreateController(quizService, quizAttemptService, userId);

        // Act
        var result = await controller.Reopen(publicCode);

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirectResult.ActionName);
        Assert.Equal("Dashboard", redirectResult.ControllerName);
        quizService.Verify(service => service.ReopenAsync(publicCode, userId), Times.Once);
    }

    [Fact]
    public async Task Edit_Get_WhenQuizDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        const string publicCode = "missing-quiz";
        const string userId = "user-42";
        var quizService = new Mock<IQuizService>();
        quizService.Setup(service => service.GetQuizForEditAsync(publicCode, userId))
            .ReturnsAsync((EditQuizDto?)null);
        var quizAttemptService = new Mock<IQuizAttemptService>();
        var controller = CreateController(quizService, quizAttemptService, userId);

        // Act
        var result = await controller.Edit(publicCode);

        // Assert
        Assert.IsType<NotFoundResult>(result);
        quizService.Verify(service => service.GetQuizForEditAsync(publicCode, userId), Times.Once);
    }

    [Fact]
    public async Task Edit_Get_WhenQuizExists_ReturnsEditView()
    {
        // Arrange
        const string publicCode = "quiz-42";
        const string userId = "user-42";
        var editQuiz = new EditQuizDto(publicCode, "A Useful Quiz", "Description", "General", DifficultyLevel.Medium, 20);
        var quizService = new Mock<IQuizService>();
        quizService.Setup(service => service.GetQuizForEditAsync(publicCode, userId)).ReturnsAsync(editQuiz);
        var quizAttemptService = new Mock<IQuizAttemptService>();
        var controller = CreateController(quizService, quizAttemptService, userId);

        // Act
        var result = await controller.Edit(publicCode);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Same(editQuiz, viewResult.Model);
        quizService.Verify(service => service.GetQuizForEditAsync(publicCode, userId), Times.Once);
    }

    [Fact]
    public async Task Edit_Post_WhenModelStateIsInvalid_ReturnsViewWithoutUpdatingQuiz()
    {
        // Arrange
        const string publicCode = "quiz-42";
        const string userId = "user-42";
        var editQuiz = new EditQuizDto(publicCode, "A Useful Quiz", "Description", "General", DifficultyLevel.Medium, 20);
        var quizService = new Mock<IQuizService>();
        var quizAttemptService = new Mock<IQuizAttemptService>();
        var controller = CreateController(quizService, quizAttemptService, userId);
        controller.ModelState.AddModelError("Title", "Title is required.");

        // Act
        var result = await controller.Edit(publicCode, editQuiz);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Same(editQuiz, viewResult.Model);
        quizService.Verify(service => service.UpdateQuizAsync(
            It.IsAny<string>(), It.IsAny<string>(), It.IsAny<EditQuizDto>()), Times.Never);
    }

    [Fact]
    public async Task Edit_Post_WhenModelStateIsValid_UpdatesQuizAndRedirectsToDetails()
    {
        // Arrange
        const string publicCode = "quiz-42";
        const string userId = "user-42";
        var editQuiz = new EditQuizDto(publicCode, "A Useful Quiz", "Description", "General", DifficultyLevel.Medium, 20);
        var quizService = new Mock<IQuizService>();
        quizService.Setup(service => service.UpdateQuizAsync(publicCode, userId, editQuiz)).Returns(Task.CompletedTask);
        var quizAttemptService = new Mock<IQuizAttemptService>();
        var controller = CreateController(quizService, quizAttemptService, userId);
        controller.TempData = new Microsoft.AspNetCore.Mvc.ViewFeatures.TempDataDictionary(
            controller.HttpContext,
            Mock.Of<Microsoft.AspNetCore.Mvc.ViewFeatures.ITempDataProvider>());

        // Act
        var result = await controller.Edit(publicCode, editQuiz);

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(QuizzesController.Details), redirectResult.ActionName);
        Assert.Equal(publicCode, redirectResult.RouteValues!["publicCode"]);
        Assert.Equal("Quiz updated successfully.", controller.TempData["SuccessMessage"]);
        quizService.Verify(service => service.UpdateQuizAsync(publicCode, userId, editQuiz), Times.Once);
    }

    [Fact]
    public async Task EditQuestion_WhenQuestionDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        const int questionId = 17;
        const string publicCode = "quiz-42";
        const string userId = "user-42";
        var quizService = new Mock<IQuizService>();
        quizService.Setup(service => service.GetQuestionForEditAsync(questionId, publicCode, userId))
            .ReturnsAsync((EditQuestionDto)null!);
        var quizAttemptService = new Mock<IQuizAttemptService>();
        var controller = CreateController(quizService, quizAttemptService, userId);

        // Act
        var result = await controller.EditQuestion(publicCode, questionId);

        // Assert
        Assert.IsType<NotFoundResult>(result);
        quizService.Verify(service => service.GetQuestionForEditAsync(questionId, publicCode, userId), Times.Once);
    }

    [Fact]
    public async Task EditQuestion_WhenQuestionExists_ReturnsEditView()
    {
        // Arrange
        const int questionId = 17;
        const string publicCode = "quiz-42";
        const string userId = "user-42";
        var editQuestion = new EditQuestionDto(questionId, publicCode, "Question?", QuestionType.MultipleChoice, 2, []);
        var quizService = new Mock<IQuizService>();
        quizService.Setup(service => service.GetQuestionForEditAsync(questionId, publicCode, userId))
            .ReturnsAsync(editQuestion);
        var quizAttemptService = new Mock<IQuizAttemptService>();
        var controller = CreateController(quizService, quizAttemptService, userId);

        // Act
        var result = await controller.EditQuestion(publicCode, questionId);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Same(editQuestion, viewResult.Model);
        quizService.Verify(service => service.GetQuestionForEditAsync(questionId, publicCode, userId), Times.Once);
    }

    [Fact]
    public async Task EditQuestion_Post_WhenModelStateIsInvalid_ReturnsViewWithoutUpdatingQuestion()
    {
        // Arrange
        const int questionId = 17;
        const string publicCode = "quiz-42";
        const string userId = "user-42";
        var editQuestion = new EditQuestionDto(questionId, publicCode, "Question?", QuestionType.MultipleChoice, 2, []);
        var quizService = new Mock<IQuizService>();
        var quizAttemptService = new Mock<IQuizAttemptService>();
        var controller = CreateController(quizService, quizAttemptService, userId);
        controller.ModelState.AddModelError("Text", "Text is required.");

        // Act
        var result = await controller.EditQuestion(publicCode, questionId, editQuestion);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Same(editQuestion, viewResult.Model);
        quizService.Verify(service => service.UpdateQuestionAsync(
            It.IsAny<int>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<EditQuestionDto>()), Times.Never);
    }

    [Fact]
    public async Task EditQuestion_Post_WhenModelStateIsValid_UpdatesQuestionAndRedirectsToDetails()
    {
        // Arrange
        const int questionId = 17;
        const string publicCode = "quiz-42";
        const string userId = "user-42";
        var editQuestion = new EditQuestionDto(questionId, publicCode, "Updated question?", QuestionType.MultipleChoice, 3, []);
        var quizService = new Mock<IQuizService>();
        quizService.Setup(service => service.UpdateQuestionAsync(questionId, publicCode, userId, editQuestion))
            .Returns(Task.CompletedTask);
        var quizAttemptService = new Mock<IQuizAttemptService>();
        var controller = CreateController(quizService, quizAttemptService, userId);
        controller.TempData = new Microsoft.AspNetCore.Mvc.ViewFeatures.TempDataDictionary(
            controller.HttpContext,
            Mock.Of<Microsoft.AspNetCore.Mvc.ViewFeatures.ITempDataProvider>());

        // Act
        var result = await controller.EditQuestion(publicCode, questionId, editQuestion);

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal(nameof(QuizzesController.Details), redirectResult.ActionName);
        Assert.Equal(publicCode, redirectResult.RouteValues!["publicCode"]);
        Assert.Equal("Question updated successfully.", controller.TempData["SuccessMessage"]);
        quizService.Verify(service => service.UpdateQuestionAsync(questionId, publicCode, userId, editQuestion), Times.Once);
    }

    [Fact]
    public async Task EditQuestion_Post_WhenServiceThrowsDomainException_ReturnsViewWithModelError()
    {
        // Arrange
        const int questionId = 17;
        const string publicCode = "quiz-42";
        const string userId = "user-42";
        const string errorMessage = "Question configuration is invalid.";
        var editQuestion = new EditQuestionDto(questionId, publicCode, "Question?", QuestionType.MultipleChoice, 2, []);
        var quizService = new Mock<IQuizService>();
        quizService.Setup(service => service.UpdateQuestionAsync(questionId, publicCode, userId, editQuestion))
            .ThrowsAsync(new InvalidQuestionConfigurationException(errorMessage));
        var quizAttemptService = new Mock<IQuizAttemptService>();
        var controller = CreateController(quizService, quizAttemptService, userId);
        controller.TempData = new Microsoft.AspNetCore.Mvc.ViewFeatures.TempDataDictionary(
            controller.HttpContext,
            Mock.Of<Microsoft.AspNetCore.Mvc.ViewFeatures.ITempDataProvider>());

        // Act
        var result = await controller.EditQuestion(publicCode, questionId, editQuestion);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Same(editQuestion, viewResult.Model);
        Assert.Equal(errorMessage, Assert.Single(controller.ModelState[string.Empty]!.Errors).ErrorMessage);
        Assert.Null(controller.TempData["SuccessMessage"]);
        quizService.Verify(service => service.UpdateQuestionAsync(questionId, publicCode, userId, editQuestion), Times.Once);
    }

}
