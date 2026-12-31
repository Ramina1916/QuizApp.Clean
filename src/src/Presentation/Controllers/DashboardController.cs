using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuizApp.Application.DTOs.Shared;
using QuizApp.Application.Interfaces;
using QuizApp.Presentation.Extensions;

namespace QuizApp.Presentation.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet]
        public async Task<IActionResult> Index([FromQuery] PaginationRequest request, CancellationToken ct)
        {
            var model = await _dashboardService.GetDashboardAsync(User.GetUserId(), request, ct);
            return View(model);
        }
    }
}

