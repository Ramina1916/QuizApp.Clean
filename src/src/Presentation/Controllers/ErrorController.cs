using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace QuizApp.Presentation.Controllers
{
    [AllowAnonymous]
    public class ErrorController : Controller
    {
        [Route("/Error/404")]
        public IActionResult NotFoundPage() => View();

        [Route("/Error/400")]
        public IActionResult BadRequestPage() => View();

        [Route("/Error/409")]
        public IActionResult ConflictPage() => View();

        [Route("/Error/500")]
        public IActionResult InternalErrorPage() => View();

        [Route("/Error/TimeExpired")]
        public IActionResult TimeExpiredPage() => View();
    }
}
