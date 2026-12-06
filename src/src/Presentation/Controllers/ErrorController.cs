using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace QuizApp.Presentation.Controllers
{
    [AllowAnonymous]
    public class ErrorController : Controller
    {
        [HttpGet("/Error/404")]
        public IActionResult NotFoundPage()
        {
            return View("NotFound");
        }

        [HttpGet("/Error/400")]
        public IActionResult BadRequest(string? message)
        {
            ViewBag.ErrorMessage = message ?? "Invalid request.";
            return View("BadRequest");
        }

        [HttpGet("/Error/409")]
        public IActionResult Conflict(string? message)
        {
            ViewBag.ErrorMessage = message ?? "Resource conflict.";
            return View("Conflict");
        }

        [HttpGet("/Error/500")]
        public IActionResult InternalError()
        {
            return View("InternalError");
        }

        [HttpGet("/Error/TimeExpired")]
        public IActionResult TimeExpired()
        {
            return View("TimeExpired");
        }
    }
}
