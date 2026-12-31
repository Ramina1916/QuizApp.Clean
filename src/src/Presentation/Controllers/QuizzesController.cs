using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using QuizApp.Application.DTOs.Attempt;
using QuizApp.Application.DTOs.Quiz;
using QuizApp.Application.Interfaces;
using QuizApp.Domain.Enums;
using QuizApp.Domain.Exceptions;
using QuizApp.Presentation.Extensions;

namespace QuizApp.Presentation.Controllers;

[Authorize]

public class QuizzesController : Controller
{
    private readonly IQuizService _quizService;
    private readonly IQuizAttemptService _quizAttemptService;

    public QuizzesController(IQuizService quizService, IQuizAttemptService quizAttemptService)
    {
        _quizService = quizService;
        _quizAttemptService = quizAttemptService;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> Index()
    {
        var dtos = await _quizService.GetActiveQuizzesAsync();
        return View(dtos);
    }

    [HttpGet("quiz/{publicCode}/{slug?}")]
    public async Task<IActionResult> Details(string publicCode, string? slug)
    {
        var dto = await _quizService.GetQuizDetailsAsync(publicCode, User.GetUserId());
        if (dto is null) return NotFound();

        var expectedSlug = dto.Title.ToSlug();
        if (!string.Equals(slug, expectedSlug, StringComparison.OrdinalIgnoreCase))
        {
            return RedirectToActionPermanent(nameof(Details), new { publicCode, slug = expectedSlug });
        }

        return View(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Start(string publicCode)
    {
        var attemptCode = await _quizAttemptService.StartAttemptAsync(publicCode, User.GetUserId());
        return RedirectToAction(nameof(Take), new { publicCode, attemptCode });
    }

    [HttpGet("quiz/{publicCode}/take/{attemptCode}")]
    public async Task<IActionResult> Take(string publicCode, string attemptCode)
    {
        var dto = await _quizAttemptService.GetTakeQuizAsync(attemptCode, User.GetUserId());
        if (dto is null) return NotFound();

        return View(dto);
    }

    [HttpPost("quiz/{publicCode}/take/{attemptCode}")]
    public async Task<IActionResult> Submit(string publicCode, string attemptCode, SubmitQuizDto model)
    {
        var submittedAttemptCode = await _quizAttemptService.SubmitAsync(attemptCode, User.GetUserId(), model.Submissions);
        return RedirectToAction(nameof(Results), new { publicCode, attemptCode = submittedAttemptCode });
    }

    [HttpGet("quiz/{publicCode}/results/{attemptCode}")]
    public async Task<IActionResult> Results(string publicCode, string attemptCode)
    {
        var dto = await _quizAttemptService.GetResultAsync(attemptCode, User.GetUserId());
        if (dto is null) return NotFound();
        return View(dto);
    }

    [HttpGet]
    public async Task<IActionResult> History()
    {
        var dtos = await _quizAttemptService.GetHistoryAsync(User.GetUserId());
        return View(dtos);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    public async Task<IActionResult> Create(CreateQuizDto model)
    {
        if (!ModelState.IsValid) return View(model);

        var newQuizCode = await _quizService.CreateQuizAsync(model, User.GetUserId());

        return RedirectToAction(nameof(Details), new { publicCode = newQuizCode });
    }

    [HttpGet]
    public IActionResult AddQuestion(string publicCode)
    {
        var model = new CreateQuestionDto(
            Text: "",
            QuestionType: QuestionType.MultipleChoice,
            Points: 1,
            Options: new List<OptionSlotDto>
            {
                new OptionSlotDto("", false),
                new OptionSlotDto("", false)
            });

        ViewBag.PublicCode = publicCode;
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> AddQuestion(string publicCode, CreateQuestionDto question)
    {
        ViewBag.PublicCode = publicCode;
        if (!ModelState.IsValid) return View(question);

        try
        {
            await _quizService.AddQuestionAsync(publicCode, User.GetUserId(), question);
            return RedirectToAction(nameof(Details), new { publicCode });
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(question);
        }
    }

    [HttpPost]
    public async Task<IActionResult> RemoveQuestion(int questionId, string publicCode)
    {
        await _quizService.RemoveQuestionAsync(questionId, publicCode, User.GetUserId());
        return RedirectToAction(nameof(Details), new { publicCode });
    }

    [HttpPost]
    public async Task<IActionResult> RemoveQuiz(string publicCode)
    {
        await _quizService.RemoveQuizAsync(publicCode, User.GetUserId());
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Publish(string publicCode)
    {
        await _quizService.PublishAsync(publicCode, User.GetUserId());
        return RedirectToAction(nameof(Details), new { publicCode });
    }

    [HttpPost]
    public async Task<IActionResult> Archive(string publicCode)
    {
        await _quizService.ArchiveAsync(publicCode, User.GetUserId());
        return RedirectToAction("Index", "Dashboard");
    }

    [HttpPost]
    public async Task<IActionResult> Reopen(string publicCode)
    {
        await _quizService.ReopenAsync(publicCode, User.GetUserId());
        return RedirectToAction("Index", "Dashboard");
    }


    [HttpGet]
    public async Task<IActionResult> Edit(string publicCode)
    {
        var dto = await _quizService.GetQuizForEditAsync(publicCode, User.GetUserId());
        if (dto is null) return NotFound();
        return View(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(string publicCode, EditQuizDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        await _quizService.UpdateQuizAsync(publicCode, User.GetUserId(), dto);
        TempData["SuccessMessage"] = "Quiz updated successfully.";
        return RedirectToAction(nameof(Details), new { publicCode });
    }

    [HttpGet("quiz/{publicCode}/Edit/{id}")]
    public async Task<IActionResult> EditQuestion(string publicCode, int id)
    {
        var dto = await _quizService.GetQuestionForEditAsync(id, publicCode, User.GetUserId());
        if (dto is null) return NotFound();

        return View(dto);
    }

    [HttpPost("quiz/{publicCode}/Edit/{id}")]
    public async Task<IActionResult> EditQuestion(string publicCode, int id, EditQuestionDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        try
        {
            await _quizService.UpdateQuestionAsync(id, publicCode, User.GetUserId(), dto);
            TempData["SuccessMessage"] = "Question updated successfully.";
            return RedirectToAction(nameof(Details), new { publicCode });
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(dto);
        }
    }
}