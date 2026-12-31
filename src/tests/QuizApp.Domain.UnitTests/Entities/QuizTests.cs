using QuizApp.Domain.Entities;
using QuizApp.Domain.Enums;
using QuizApp.Domain.Exceptions;

namespace QuizApp.Domain.UnitTests.Entities;

public class QuizTests
{
    [Fact]
    public void UpdateDetails_DraftQuiz_TrimsAndUpdatesDetails()
    {
        // Arrange
        var quiz = CreateQuiz();

        // Act
        quiz.UpdateDetails("  Updated title  ", "  Updated description  ", "  Updated category  ", DifficultyLevel.Hard, 30);

        // Assert
        Assert.Equal("Updated title", quiz.Title);
        Assert.Equal("Updated description", quiz.Description);
        Assert.Equal("Updated category", quiz.Category);
        Assert.Equal(DifficultyLevel.Hard, quiz.Difficulty);
        Assert.Equal(30, quiz.TimeLimitMinutes);
    }

    [Fact]
    public void UpdateDetails_NullDescription_UpdatesDescriptionToNull()
    {
        // Arrange
        var quiz = CreateQuiz();

        // Act
        quiz.UpdateDetails("Updated title", null, "Updated category", DifficultyLevel.Medium, 20);

        // Assert
        Assert.Null(quiz.Description);
        Assert.Equal("Updated title", quiz.Title);
        Assert.Equal("Updated category", quiz.Category);
    }

    [Fact]
    public void UpdateDetails_NonDraftQuiz_ThrowsQuizNotEditableException()
    {
        // Arrange
        var quiz = CreateQuiz();
        quiz.Publish();
        var originalTitle = quiz.Title;

        // Act
        Assert.Throws<QuizNotEditableException>(() =>
            quiz.UpdateDetails("Changed title", null, "Changed category", DifficultyLevel.Hard, 25));

        // Assert
        Assert.Equal(originalTitle, quiz.Title);
    }

    [Fact]
    public void UpdateDetails_NullTitle_ThrowsArgumentNullException()
    {
        // Arrange
        var quiz = CreateQuiz();

        // Act
        var exception = Assert.Throws<ArgumentNullException>(() =>
            quiz.UpdateDetails(null!, "Description", "Category", DifficultyLevel.Easy, 10));

        // Assert
        Assert.Equal("title", exception.ParamName);
    }

    [Fact]
    public void UpdateDetails_NullCategory_ThrowsArgumentNullException()
    {
        // Arrange
        var quiz = CreateQuiz();

        // Act
        var exception = Assert.Throws<ArgumentNullException>(() =>
            quiz.UpdateDetails("Title", "Description", null!, DifficultyLevel.Easy, 10));

        // Assert
        Assert.Equal("category", exception.ParamName);
    }

    [Theory]
    [InlineData("   ", "Category", 10, "title")]
    [InlineData("Title", "   ", 10, "category")]
    [InlineData("Title", "Category", 0, "timeLimitMinutes")]
    [InlineData("Title", "Category", 121, "timeLimitMinutes")]
    public void UpdateDetails_InvalidValues_ThrowsArgumentException(string title, string category, int timeLimitMinutes, string parameterName)
    {
        // Arrange
        var quiz = CreateQuiz();

        // Act
        var exception = Assert.Throws<ArgumentException>(() =>
            quiz.UpdateDetails(title, null, category, DifficultyLevel.Easy, timeLimitMinutes));

        // Assert
        Assert.Equal(parameterName, exception.ParamName);
    }

    [Fact]
    public void UpdateDetails_MaximumTitleAndCategoryLengths_AcceptsValues()
    {
        // Arrange
        var quiz = CreateQuiz();
        var title = new string('t', 200);
        var category = new string('c', 50);

        // Act
        quiz.UpdateDetails(title, null, category, DifficultyLevel.Easy, 120);

        // Assert
        Assert.Equal(title, quiz.Title);
        Assert.Equal(category, quiz.Category);
        Assert.Equal(120, quiz.TimeLimitMinutes);
    }

    [Fact]
    public void UpdateDetails_TitleExceedsMaximumLength_ThrowsArgumentException()
    {
        // Arrange
        var quiz = CreateQuiz();
        var title = new string('t', 201);

        // Act
        var exception = Assert.Throws<ArgumentException>(() =>
            quiz.UpdateDetails(title, null, "Category", DifficultyLevel.Easy, 10));

        // Assert
        Assert.Equal("title", exception.ParamName);
        Assert.Equal("Quiz title", quiz.Title);
    }

    [Fact]
    public void UpdateDetails_CategoryExceedsMaximumLength_ThrowsArgumentException()
    {
        // Arrange
        var quiz = CreateQuiz();
        var category = new string('c', 51);

        // Act
        var exception = Assert.Throws<ArgumentException>(() =>
            quiz.UpdateDetails("Title", null, category, DifficultyLevel.Easy, 10));

        // Assert
        Assert.Equal("category", exception.ParamName);
        Assert.Equal("Quiz title", quiz.Title);
    }


    [Fact]
    public void Publish_NonDraftQuiz_ThrowsQuizCannotBePublishedException()
    {
        // Arrange
        var quiz = CreateQuiz();
        quiz.Publish();

        // Act
        Assert.Throws<QuizCannotBePublishedException>(() => quiz.Publish());

        // Assert
        Assert.Equal(QuizStatus.Active, quiz.Status);
    }

    [Fact]
    public void Publish_MultipleChoiceWithFewerThanTwoOptions_ThrowsInvalidQuestionConfigurationException()
    {
        // Arrange
        var quiz = CreateQuiz();
        var question = CreateQuestion(QuestionType.MultipleChoice);
        question.AddOption("Only option", true);
        quiz.Questions.Add(question);

        // Act
        var exception = Assert.Throws<InvalidQuestionConfigurationException>(() => quiz.Publish());

        // Assert
        Assert.Equal("Multiple Choice question needs ≥ 2 options.", exception.Message);
        Assert.Equal(QuizStatus.Draft, quiz.Status);
    }

    [Fact]
    public void Publish_MultipleChoiceWithoutCorrectAnswer_ThrowsInvalidQuestionConfigurationException()
    {
        // Arrange
        var quiz = CreateQuiz();
        var question = CreateQuestion(QuestionType.MultipleChoice);
        question.AddOption("First option", false);
        question.AddOption("Second option", false);
        quiz.Questions.Add(question);

        // Act
        var exception = Assert.Throws<InvalidQuestionConfigurationException>(() => quiz.Publish());

        // Assert
        Assert.Equal("Question needs exactly one correct answer.", exception.Message);
        Assert.Equal(QuizStatus.Draft, quiz.Status);
    }

    [Fact]
    public void Publish_TrueFalseWithoutCorrectAnswer_ThrowsInvalidQuestionConfigurationException()
    {
        // Arrange
        var quiz = CreateQuiz();
        var question = CreateQuestion(QuestionType.TrueFalse);
        question.AddOption("True", false);
        question.AddOption("False", false);
        quiz.Questions.Add(question);

        // Act
        var exception = Assert.Throws<InvalidQuestionConfigurationException>(() => quiz.Publish());

        // Assert
        Assert.Equal("Question needs exactly one correct answer.", exception.Message);
        Assert.Equal(QuizStatus.Draft, quiz.Status);
    }

    [Fact]
    public void Publish_ShortAnswerWithoutAnswer_ThrowsInvalidQuestionConfigurationException()
    {
        // Arrange
        var quiz = CreateQuiz();
        quiz.Questions.Add(CreateQuestion(QuestionType.ShortAnswer));

        // Act
        var exception = Assert.Throws<InvalidQuestionConfigurationException>(() => quiz.Publish());

        // Assert
        Assert.Equal("Short Answer question needs an acceptable answer.", exception.Message);
        Assert.Equal(QuizStatus.Draft, quiz.Status);
    }

    [Fact]
    public void Publish_ValidQuestions_ActivatesQuiz()
    {
        // Arrange
        var quiz = CreateQuiz();
        var multipleChoice = CreateQuestion(QuestionType.MultipleChoice);
        multipleChoice.AddOption("Correct", true);
        multipleChoice.AddOption("Incorrect", false);
        var trueFalse = CreateQuestion(QuestionType.TrueFalse);
        trueFalse.AddOption("True", true);
        trueFalse.AddOption("False", false);
        var shortAnswer = CreateQuestion(QuestionType.ShortAnswer);
        shortAnswer.AddOption("Accepted answer", false);
        quiz.Questions.Add(multipleChoice);
        quiz.Questions.Add(trueFalse);
        quiz.Questions.Add(shortAnswer);

        // Act
        quiz.Publish();

        // Assert
        Assert.Equal(QuizStatus.Active, quiz.Status);
    }

    [Fact]
    public void Publish_DraftWithoutQuestions_ActivatesQuiz()
    {
        // Arrange
        var quiz = CreateQuiz();

        // Act
        quiz.Publish();

        // Assert
        Assert.Equal(QuizStatus.Active, quiz.Status);
    }

    [Fact]
    public void Archive_DraftQuiz_ThrowsQuizCannotBeArchivedException()
    {
        // Arrange
        var quiz = CreateQuiz();

        // Act
        Assert.Throws<QuizCannotBeArchivedException>(() => quiz.Archive());

        // Assert
        Assert.Equal(QuizStatus.Draft, quiz.Status);
    }

    [Fact]
    public void Archive_ActiveQuiz_ArchivesQuiz()
    {
        // Arrange
        var quiz = CreateQuiz();
        quiz.Publish();

        // Act
        quiz.Archive();

        // Assert
        Assert.Equal(QuizStatus.Archived, quiz.Status);
    }

    [Fact]
    public void Archive_ArchivedQuiz_ThrowsQuizCannotBeArchivedException()
    {
        // Arrange
        var quiz = CreateQuiz();
        quiz.Publish();
        quiz.Archive();

        // Act
        Assert.Throws<QuizCannotBeArchivedException>(() => quiz.Archive());

        // Assert
        Assert.Equal(QuizStatus.Archived, quiz.Status);
    }

    [Fact]
    public void Reopen_DraftQuiz_ThrowsQuizCannotBeReopenedException()
    {
        // Arrange
        var quiz = CreateQuiz();

        // Act
        Assert.Throws<QuizCannotBeReopenedException>(() => quiz.Reopen());

        // Assert
        Assert.Equal(QuizStatus.Draft, quiz.Status);
    }

    [Fact]
    public void Reopen_ActiveQuiz_ThrowsQuizCannotBeReopenedException()
    {
        // Arrange
        var quiz = CreateQuiz();
        quiz.Publish();

        // Act
        Assert.Throws<QuizCannotBeReopenedException>(() => quiz.Reopen());

        // Assert
        Assert.Equal(QuizStatus.Active, quiz.Status);
    }

    [Fact]
    public void Reopen_ArchivedQuiz_ActivatesQuiz()
    {
        // Arrange
        var quiz = CreateQuiz();
        quiz.Publish();
        quiz.Archive();

        // Act
        quiz.Reopen();

        // Assert
        Assert.Equal(QuizStatus.Active, quiz.Status);
    }

    [Fact]
    public void Delete_NonDraftQuiz_ThrowsQuizCannotBeDeletedException()
    {
        // Arrange
        var quiz = CreateQuiz();
        quiz.Publish();

        // Act
        Assert.Throws<QuizCannotBeDeletedException>(() => quiz.Delete());

        // Assert
        Assert.False(quiz.IsDeleted);
        Assert.Null(quiz.DeletedAt);
    }

    [Fact]
    public void Delete_DraftQuiz_SoftDeletesQuizIdempotently()
    {
        // Arrange
        var quiz = CreateQuiz();

        // Act
        quiz.Delete();
        var firstDeletedAt = quiz.DeletedAt;
        quiz.Delete();

        // Assert
        Assert.True(quiz.IsDeleted);
        Assert.NotNull(firstDeletedAt);
        Assert.Equal(firstDeletedAt, quiz.DeletedAt);
    }
    [Fact]
    public void Constructor_ValidValues_TrimsTextAndInitializesQuiz()
    {
        // Arrange
        var beforeConstruction = DateTime.UtcNow;

        // Act
        var quiz = new Quiz("  New quiz  ", "  Quiz description  ", "  Science  ", DifficultyLevel.Hard, 45, "user-42");
        var afterConstruction = DateTime.UtcNow;

        // Assert
        Assert.Equal("New quiz", quiz.Title);
        Assert.Equal("Quiz description", quiz.Description);
        Assert.Equal("Science", quiz.Category);
        Assert.Equal(DifficultyLevel.Hard, quiz.Difficulty);
        Assert.Equal(45, quiz.TimeLimitMinutes);
        Assert.Equal("user-42", quiz.CreatedByUserId);
        Assert.Equal(QuizStatus.Draft, quiz.Status);
        Assert.InRange(quiz.CreatedAt, beforeConstruction, afterConstruction);
        Assert.Equal(8, quiz.PublicCode.Length);
        Assert.All(quiz.PublicCode, character => Assert.Contains(character, "abcdefghijklmnopqrstuvwxyz0123456789"));
    }
    [Fact]
    public void Constructor_NullTitle_ThrowsArgumentNullException()
    {
        // Arrange
        string? title = null;

        // Act
        var exception = Assert.Throws<ArgumentNullException>(() =>
            new Quiz(title!, "Description", "Category", DifficultyLevel.Easy, 10, "user-1"));

        // Assert
        Assert.Equal("title", exception.ParamName);
    }

    [Fact]
    public void Constructor_NullCategory_ThrowsArgumentNullException()
    {
        // Arrange
        string? category = null;

        // Act
        var exception = Assert.Throws<ArgumentNullException>(() =>
            new Quiz("Title", "Description", category!, DifficultyLevel.Easy, 10, "user-1"));

        // Assert
        Assert.Equal("category", exception.ParamName);
    }

    [Fact]
    public void Constructor_NullCreatedByUserId_ThrowsArgumentNullException()
    {
        // Arrange
        string? createdByUserId = null;

        // Act
        var exception = Assert.Throws<ArgumentNullException>(() =>
            new Quiz("Title", "Description", "Category", DifficultyLevel.Easy, 10, createdByUserId!));

        // Assert
        Assert.Equal("createdByUserId", exception.ParamName);
    }

    [Theory]
    [InlineData("   ", "Category", 10, "title")]
    [InlineData("Title", "   ", 10, "category")]
    [InlineData("Title", "Category", 0, "timeLimitMinutes")]
    [InlineData("Title", "Category", 121, "timeLimitMinutes")]
    public void Constructor_InvalidValues_ThrowsArgumentException(string title, string category, int timeLimitMinutes, string parameterName)
    {
        // Arrange

        // Act
        var exception = Assert.Throws<ArgumentException>(() =>
            new Quiz(title, null, category, DifficultyLevel.Easy, timeLimitMinutes, "user-1"));

        // Assert
        Assert.Equal(parameterName, exception.ParamName);
    }

    [Fact]
    public void Constructor_TitleExceedsMaximumLength_ThrowsArgumentException()
    {
        // Arrange
        var title = new string('t', 201);

        // Act
        var exception = Assert.Throws<ArgumentException>(() =>
            new Quiz(title, null, "Category", DifficultyLevel.Easy, 10, "user-1"));

        // Assert
        Assert.Equal("title", exception.ParamName);
    }

    [Fact]
    public void Constructor_CategoryExceedsMaximumLength_ThrowsArgumentException()
    {
        // Arrange
        var category = new string('c', 51);

        // Act
        var exception = Assert.Throws<ArgumentException>(() =>
            new Quiz("Title", null, category, DifficultyLevel.Easy, 10, "user-1"));

        // Assert
        Assert.Equal("category", exception.ParamName);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(120)]
    public void Constructor_TimeLimitAtInclusiveBoundary_CreatesQuiz(int timeLimitMinutes)
    {
        // Arrange
        var title = new string('t', 200);
        var category = new string('c', 50);

        // Act
        var quiz = new Quiz(title, null, category, DifficultyLevel.Unspecified, timeLimitMinutes, "user-1");

        // Assert
        Assert.Equal(title, quiz.Title);
        Assert.Equal(category, quiz.Category);
        Assert.Equal(timeLimitMinutes, quiz.TimeLimitMinutes);
        Assert.Equal(DifficultyLevel.Unspecified, quiz.Difficulty);
    }

    [Fact]
    public void Constructor_NullDescription_LeavesDescriptionNull()
    {
        // Arrange

        // Act
        var quiz = new Quiz("Title", null, "Category", DifficultyLevel.Medium, 10, "user-1");

        // Assert
        Assert.Null(quiz.Description);
    }





    private static Quiz CreateQuiz()
    {
        return new Quiz("Quiz title", "Quiz description", "Quiz category", DifficultyLevel.Easy, 10, "user-1");
    }

    private static Question CreateQuestion(QuestionType questionType)
    {
        return new Question(1, "Question text", questionType, 0, 1);
    }
}
