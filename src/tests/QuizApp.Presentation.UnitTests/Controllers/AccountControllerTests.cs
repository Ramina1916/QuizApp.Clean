using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Routing;
using Moq;
using QuizApp.Application.DTOs.Auth;
using QuizApp.Application.Interfaces.Auth;
using QuizApp.Presentation.Controllers;
using Microsoft.Extensions.Configuration;

namespace QuizApp.Presentation.UnitTests.Controllers;

public class AccountControllerTests
{
    [Fact]
    public void Login_Get_ReturnsEmptyLoginViewAndStoresReturnUrl()
    {
        // Arrange
        var auth = new Mock<IAuthService>();
        var config = new Mock<IConfiguration>();
        var controller = new AccountController(auth.Object, config.Object);
        const string returnUrl = "/quizzes";

        // Act
        var result = controller.Login(returnUrl);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<LoginDto>(viewResult.Model);
        Assert.Equal("", model.Email);
        Assert.Equal("", model.Password);
        Assert.Equal(returnUrl, controller.ViewData["ReturnUrl"]);
        auth.Verify(service => service.LoginAsync(It.IsAny<LoginDto>()), Times.Never);
    }

    [Fact]
    public void Login_GetWithoutReturnUrl_StoresNullAndReturnsLoginView()
    {
        // Arrange
        var auth = new Mock<IAuthService>();
        var config = new Mock<IConfiguration>();
        var controller = new AccountController(auth.Object, config.Object);

        // Act
        var result = controller.Login();

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.IsType<LoginDto>(viewResult.Model);
        Assert.Null(controller.ViewData["ReturnUrl"]);
    }

    [Fact]
    public async Task Login_PostInvalidModel_ReturnsViewWithoutCallingAuth()
    {
        // Arrange
        var auth = new Mock<IAuthService>(MockBehavior.Loose);
        var controller = CreateController(auth.Object, CreateConfiguration());
        var dto = new LoginDto("person@example.com", "password");
        controller.ModelState.AddModelError(nameof(LoginDto.Email), "Invalid email");

        // Act
        var result = await controller.Login(dto, "/quizzes");

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Same(dto, viewResult.Model);
        auth.Verify(service => service.LoginAsync(It.IsAny<LoginDto>()), Times.Never);
    }

    [Fact]
    public async Task Login_PostLockedOut_ReturnsViewWithLockoutError()
    {
        // Arrange
        var auth = new Mock<IAuthService>(MockBehavior.Loose);
        var dto = new LoginDto("person@example.com", "password");
        auth.Setup(service => service.LoginAsync(dto))
            .ReturnsAsync(AuthResult.LockedOut());
        var controller = CreateController(auth.Object, CreateConfiguration());

        // Act
        var result = await controller.Login(dto, "/quizzes");

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Same(dto, viewResult.Model);
        Assert.Equal("This account is temporarily locked. Try again later.", controller.ModelState[string.Empty]!.Errors.Single().ErrorMessage);
        auth.Verify(service => service.LoginAsync(dto), Times.Once);
    }

    [Fact]
    public async Task Login_PostFailedWithErrors_ReturnsViewAndAddsEachError()
    {
        // Arrange
        var auth = new Mock<IAuthService>(MockBehavior.Loose);
        var dto = new LoginDto("person@example.com", "wrong-password");
        auth.Setup(service => service.LoginAsync(dto))
            .ReturnsAsync(AuthResult.Failed("Invalid credentials", "Try again"));
        var controller = CreateController(auth.Object, CreateConfiguration());

        // Act
        var result = await controller.Login(dto);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Same(dto, viewResult.Model);
        Assert.Equal(new[] { "Invalid credentials", "Try again" }, controller.ModelState[string.Empty]!.Errors.Select(error => error.ErrorMessage));
        auth.Verify(service => service.LoginAsync(dto), Times.Once);
    }

    [Fact]
    public async Task Login_PostFailedWithoutErrors_ReturnsViewWithoutAddingErrors()
    {
        // Arrange
        var auth = new Mock<IAuthService>(MockBehavior.Loose);
        var dto = new LoginDto("person@example.com", "wrong-password");
        auth.Setup(service => service.LoginAsync(dto)).ReturnsAsync(new AuthResult(false));
        var controller = CreateController(auth.Object, CreateConfiguration());

        // Act
        var result = await controller.Login(dto);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Same(dto, viewResult.Model);
        Assert.Empty(controller.ModelState.Values.SelectMany(entry => entry.Errors));
        Assert.Equal(0, controller.HttpContext.Response.Headers.SetCookie.Count);
        auth.Verify(service => service.LoginAsync(dto), Times.Once);
    }

    [Fact]
    public async Task Login_PostSucceededWithLocalReturnUrl_WritesCookieAndRedirectsLocally()
    {
        // Arrange
        var auth = new Mock<IAuthService>(MockBehavior.Loose);
        var dto = new LoginDto("person@example.com", "password");
        auth.Setup(service => service.LoginAsync(dto)).ReturnsAsync(AuthResult.Success("login-token"));
        var controller = CreateController(auth.Object, CreateConfiguration());

        // Act
        var result = await controller.Login(dto, "/quizzes");

        // Assert
        var redirectResult = Assert.IsType<RedirectResult>(result);
        Assert.Equal("/quizzes", redirectResult.Url);
        Assert.Contains("QuizApp.Auth=login-token", controller.HttpContext.Response.Headers.SetCookie.ToString());
        auth.Verify(service => service.LoginAsync(dto), Times.Once);
    }

    [Fact]
    public async Task Login_PostSucceededWithExternalReturnUrl_WritesCookieAndRedirectsToQuizzes()
    {
        // Arrange
        var auth = new Mock<IAuthService>(MockBehavior.Loose);
        var dto = new LoginDto("person@example.com", "password");
        auth.Setup(service => service.LoginAsync(dto)).ReturnsAsync(AuthResult.Success("login-token"));
        var controller = CreateController(auth.Object, CreateConfiguration());

        // Act
        var result = await controller.Login(dto, "https://malicious.example");

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirectResult.ActionName);
        Assert.Equal("Quizzes", redirectResult.ControllerName);
        Assert.Contains("QuizApp.Auth=login-token", controller.HttpContext.Response.Headers.SetCookie.ToString());
        auth.Verify(service => service.LoginAsync(dto), Times.Once);
    }

    [Fact]
    public void Register_Get_ReturnsEmptyRegisterViewAndStoresReturnUrl()
    {
        // Arrange
        var auth = new Mock<IAuthService>();
        var config = new Mock<IConfiguration>();
        var controller = new AccountController(auth.Object, config.Object);
        const string returnUrl = "/quizzes";

        // Act
        var result = controller.Register(returnUrl);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<RegisterDto>(viewResult.Model);
        Assert.Equal("", model.Name);
        Assert.Equal("", model.Email);
        Assert.Equal("", model.Password);
        Assert.Equal("", model.ConfirmPassword);
        Assert.Equal(returnUrl, controller.ViewData["ReturnUrl"]);
        auth.Verify(service => service.RegisterAsync(It.IsAny<RegisterDto>()), Times.Never);
    }

    [Fact]
    public void Register_GetWithoutReturnUrl_StoresNullAndReturnsRegisterView()
    {
        // Arrange
        var auth = new Mock<IAuthService>();
        var config = new Mock<IConfiguration>();
        var controller = new AccountController(auth.Object, config.Object);

        // Act
        var result = controller.Register();

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.IsType<RegisterDto>(viewResult.Model);
        Assert.Null(controller.ViewData["ReturnUrl"]);
    }

    [Fact]
    public async Task Register_PostInvalidModel_ReturnsViewWithoutCallingAuth()
    {
        // Arrange
        var auth = new Mock<IAuthService>(MockBehavior.Loose);
        var controller = CreateController(auth.Object, CreateConfiguration());
        var dto = new RegisterDto("Person", "person@example.com", "password", "password");
        controller.ModelState.AddModelError(nameof(RegisterDto.Email), "Invalid email");

        // Act
        var result = await controller.Register(dto, "/quizzes");

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Same(dto, viewResult.Model);
        auth.Verify(service => service.RegisterAsync(It.IsAny<RegisterDto>()), Times.Never);
    }

    [Fact]
    public async Task Register_PostFailedWithErrors_ReturnsViewAndAddsEachError()
    {
        // Arrange
        var auth = new Mock<IAuthService>(MockBehavior.Loose);
        var dto = new RegisterDto("Person", "person@example.com", "password", "password");
        auth.Setup(service => service.RegisterAsync(dto))
            .ReturnsAsync(AuthResult.Failed("Email is already registered", "Registration unavailable"));
        var controller = CreateController(auth.Object, CreateConfiguration());

        // Act
        var result = await controller.Register(dto);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Same(dto, viewResult.Model);
        Assert.Equal(new[] { "Email is already registered", "Registration unavailable" }, controller.ModelState[string.Empty]!.Errors.Select(error => error.ErrorMessage));
        Assert.Equal(0, controller.HttpContext.Response.Headers.SetCookie.Count);
        auth.Verify(service => service.RegisterAsync(dto), Times.Once);
    }

    [Fact]
    public async Task Register_PostFailedWithoutErrors_ReturnsViewWithoutAddingErrors()
    {
        // Arrange
        var auth = new Mock<IAuthService>(MockBehavior.Loose);
        var dto = new RegisterDto("Person", "person@example.com", "password", "password");
        auth.Setup(service => service.RegisterAsync(dto)).ReturnsAsync(new AuthResult(false));
        var controller = CreateController(auth.Object, CreateConfiguration());

        // Act
        var result = await controller.Register(dto);

        // Assert
        var viewResult = Assert.IsType<ViewResult>(result);
        Assert.Same(dto, viewResult.Model);
        Assert.Empty(controller.ModelState.Values.SelectMany(entry => entry.Errors));
        Assert.Equal(0, controller.HttpContext.Response.Headers.SetCookie.Count);
        auth.Verify(service => service.RegisterAsync(dto), Times.Once);
    }

    [Fact]
    public async Task Register_PostSucceededWithLocalReturnUrl_WritesCookieAndRedirectsLocally()
    {
        // Arrange
        var auth = new Mock<IAuthService>(MockBehavior.Loose);
        var dto = new RegisterDto("Person", "person@example.com", "password", "password");
        auth.Setup(service => service.RegisterAsync(dto)).ReturnsAsync(AuthResult.Success("register-token"));
        var controller = CreateController(auth.Object, CreateConfiguration());

        // Act
        var result = await controller.Register(dto, "/quizzes");

        // Assert
        var redirectResult = Assert.IsType<RedirectResult>(result);
        Assert.Equal("/quizzes", redirectResult.Url);
        Assert.Contains("QuizApp.Auth=register-token", controller.HttpContext.Response.Headers.SetCookie.ToString());
        auth.Verify(service => service.RegisterAsync(dto), Times.Once);
    }

    [Fact]
    public async Task Register_PostSucceededWithExternalReturnUrl_WritesCookieAndRedirectsToQuizzes()
    {
        // Arrange
        var auth = new Mock<IAuthService>(MockBehavior.Loose);
        var dto = new RegisterDto("Person", "person@example.com", "password", "password");
        auth.Setup(service => service.RegisterAsync(dto)).ReturnsAsync(AuthResult.Success("register-token"));
        var controller = CreateController(auth.Object, CreateConfiguration());

        // Act
        var result = await controller.Register(dto, "https://malicious.example");

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirectResult.ActionName);
        Assert.Equal("Quizzes", redirectResult.ControllerName);
        Assert.Contains("QuizApp.Auth=register-token", controller.HttpContext.Response.Headers.SetCookie.ToString());
        auth.Verify(service => service.RegisterAsync(dto), Times.Once);
    }

    [Fact]
    public void Logout_ClearsAuthCookieAndRedirectsToQuizzesIndex()
    {
        // Arrange
        var auth = new Mock<IAuthService>(MockBehavior.Loose);
        var controller = CreateController(auth.Object, CreateConfiguration());

        // Act
        var result = controller.Logout();

        // Assert
        var redirectResult = Assert.IsType<RedirectToActionResult>(result);
        Assert.Equal("Index", redirectResult.ActionName);
        Assert.Equal("Quizzes", redirectResult.ControllerName);
        var setCookieHeader = Assert.Single(controller.HttpContext.Response.Headers.SetCookie);
        Assert.Contains("QuizApp.Auth=", setCookieHeader);
        Assert.Contains("expires=Thu, 01 Jan 1970", setCookieHeader, StringComparison.OrdinalIgnoreCase);
        auth.Verify(service => service.LoginAsync(It.IsAny<LoginDto>()), Times.Never);
        auth.Verify(service => service.RegisterAsync(It.IsAny<RegisterDto>()), Times.Never);
    }

    private static AccountController CreateController(IAuthService auth, IConfiguration config)
    {
        var controller = new AccountController(auth, config);
        var httpContext = new DefaultHttpContext();
        var actionContext = new ActionContext(httpContext, new Microsoft.AspNetCore.Routing.RouteData(), new ControllerActionDescriptor());
        controller.ControllerContext = new ControllerContext(actionContext);
        controller.Url = new UrlHelper(actionContext);
        return controller;
    }

    private static IConfiguration CreateConfiguration()
    {
        var section = new Mock<IConfigurationSection>(MockBehavior.Loose);
        section.SetupGet(configurationSection => configurationSection.Value).Returns("30");
        var config = new Mock<IConfiguration>(MockBehavior.Loose);
        config.Setup(configuration => configuration.GetSection("JwtSettings:ExpirationInMinutes")).Returns(section.Object);
        return config.Object;
    }
}
