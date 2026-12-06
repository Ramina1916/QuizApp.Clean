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

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var dto = await _quizService.GetQuizDetailsAsync(id, User.GetUserId());
        if (dto is null) return NotFound();

        return View(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Start(int quizId)
    {
        var attemptId = await _quizAttemptService.StartAttemptAsync(quizId, User.GetUserId());
        return RedirectToAction(nameof(Take), new { attemptId });

    }

    [HttpGet]
    public async Task<IActionResult> Take(int attemptId)
    {
        var dto = await _quizAttemptService.GetTakeQuizAsync(attemptId, User.GetUserId());
        return View(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Submit(SubmitQuizDto model)
    {
        var attemptId = await _quizAttemptService.SubmitAsync(model.AttemptId, User.GetUserId(), model.Submissions);
        return RedirectToAction(nameof(Results), new { id = attemptId });
    }

    [HttpGet]
    public async Task<IActionResult> Results(int id)
    {
        var dto = await _quizAttemptService.GetResultAsync(id, User.GetUserId());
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
        var newQuizId = await _quizService.CreateQuizAsync(model, User.GetUserId());
        return RedirectToAction(nameof(Details), new { id = newQuizId });
    }

    [HttpGet]
    public IActionResult AddQuestion(int quizId)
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

        ViewBag.QuizId = quizId;

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> AddQuestion(int quizId, CreateQuestionDto question)
    {
        ViewBag.QuizId = quizId;
        if (!ModelState.IsValid) return View(question);

        try
        {
            await _quizService.AddQuestionAsync(quizId, User.GetUserId(), question);
            return RedirectToAction(nameof(Details), new { id = quizId });
        }
        // ✅ Catch ONLY Domain exceptions here to preserve form data
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(question); // User stays on the page, data is preserved!
        }

    }

    [HttpPost]
    public async Task<IActionResult> RemoveQuestion(int questionId, int quizId)
    {

        await _quizService.RemoveQuestionAsync(questionId, quizId, User.GetUserId());
        return RedirectToAction(nameof(Details), new { id = quizId });

    }

    [HttpPost]
    public async Task<IActionResult> RemoveQuiz(int quizId)
    {

        await _quizService.RemoveQuizAsync(quizId, User.GetUserId());
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Publish(int id)
    {

        await _quizService.PublishAsync(id, User.GetUserId());
        return RedirectToAction(nameof(Details), new { id });

    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var dto = await _quizService.GetQuizForEditAsync(id, User.GetUserId());
        if (dto is null) return NotFound();
        return View(dto);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(int id, EditQuizDto dto)
    {
        if (!ModelState.IsValid) return View(dto with { Id = id });

        await _quizService.UpdateQuizAsync(id, User.GetUserId(), dto);
        TempData["SuccessMessage"] = "Quiz updated successfully.";
        return RedirectToAction(nameof(Details), new { id });

    }

    [HttpGet]
    public async Task<IActionResult> EditQuestion(int quizId, int id)
    {
        var dto = await _quizService.GetQuestionForEditAsync(id, quizId, User.GetUserId());
        if (dto is null) return NotFound();

        return View(dto);
    }

    [HttpPost]
    public async Task<IActionResult> EditQuestion(int quizId, int id, EditQuestionDto dto)
    {
        if (!ModelState.IsValid) return View(dto with { QuizId = quizId });

        try
        {
            await _quizService.UpdateQuestionAsync(id, quizId, User.GetUserId(), dto);
            TempData["SuccessMessage"] = "Question updated successfully.";
            return RedirectToAction(nameof(Details), new { id = quizId });
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(dto with { QuizId = quizId });
        }

    }
}