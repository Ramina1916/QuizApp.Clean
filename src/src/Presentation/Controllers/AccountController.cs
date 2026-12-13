using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuizApp.Application.DTOs.Auth;
using QuizApp.Application.Interfaces.Auth;
using QuizApp.Presentation.Extensions;

namespace QuizApp.Presentation.Controllers;

[AllowAnonymous]
public class AccountController : Controller
{
    private readonly IAuthService _auth;
    private readonly IConfiguration _config;

    public AccountController(IAuthService auth, IConfiguration config)
    {
        _auth = auth;
        _config = config;
    }


    private IActionResult RedirectToLocal(string? returnUrl) =>
        Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl!) : RedirectToAction("Index", "Quizzes");


    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new LoginDto("", ""));
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginDto dto, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(dto);

        var result = await _auth.LoginAsync(dto);

        if (result.IsLockedOut)
        {
            ModelState.AddModelError(string.Empty, "This account is temporarily locked. Try again later.");
            return View(dto);
        }

        if (!result.Succeeded)
        {
            foreach (var error in result.Errors ?? Array.Empty<string>())
                ModelState.AddModelError(string.Empty, error);
            return View(dto);
        }

        Response.WriteAuthCookie(result.Token!, _config.GetValue<int>("JwtSettings:ExpirationInMinutes"));

        return RedirectToLocal(returnUrl);
    }


    [HttpGet]
    public IActionResult Register(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View(new RegisterDto("", "", "", ""));
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterDto dto, string? returnUrl = null)
    {
        if (!ModelState.IsValid) return View(dto);

        var result = await _auth.RegisterAsync(dto);


        if (!result.Succeeded)
        {
            foreach (var error in result.Errors ?? Array.Empty<string>())
                ModelState.AddModelError(string.Empty, error);
            return View(dto);
        }

        Response.WriteAuthCookie(result.Token!, _config.GetValue<int>("JwtSettings:ExpirationInMinutes"));

        return RedirectToLocal(returnUrl);
    }

    [HttpPost]
    public IActionResult Logout()
    {
        Response.ClearAuthCookie();

        return RedirectToAction("Index", "Quizzes");
    }
}

