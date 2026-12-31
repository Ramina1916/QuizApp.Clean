using QuizApp.Application.DTOs.Quiz;
using QuizApp.Application.Validators;
using QuizApp.Domain.Enums;

namespace QuizApp.Application.UnitTests.Validators;

public class EditQuizDtoValidatorTests
{
    [Fact]
    public void Validate_ValidQuiz_IsValid()
    {
        // Arrange
        var validator = new EditQuizDtoValidator();
        var dto = new EditQuizDto("quiz-code", "Quiz title", "Quiz description", "General", DifficultyLevel.Medium, 30);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_EmptyTitle_ReturnsRequiredMessage()
    {
        // Arrange
        var validator = new EditQuizDtoValidator();
        var dto = new EditQuizDto("quiz-code", string.Empty, null, "General", DifficultyLevel.Easy, 30);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Title is required.");
    }

    [Fact]
    public void Validate_TitleLongerThanMaximumLength_ReturnsLengthMessage()
    {
        // Arrange
        var validator = new EditQuizDtoValidator();
        var dto = new EditQuizDto("quiz-code", new string('t', 201), null, "General", DifficultyLevel.Easy, 30);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Title cannot exceed 200 characters.");
    }

    [Fact]
    public void Validate_DescriptionLongerThanMaximumLength_ReturnsLengthMessage()
    {
        // Arrange
        var validator = new EditQuizDtoValidator();
        var dto = new EditQuizDto("quiz-code", "Quiz title", new string('d', 1001), "General", DifficultyLevel.Easy, 30);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Description cannot exceed 1000 characters.");
    }

    [Fact]
    public void Validate_EmptyCategory_ReturnsRequiredMessage()
    {
        // Arrange
        var validator = new EditQuizDtoValidator();
        var dto = new EditQuizDto("quiz-code", "Quiz title", null, string.Empty, DifficultyLevel.Easy, 30);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Category is required.");
    }

    [Fact]
    public void Validate_CategoryLongerThanMaximumLength_ReturnsLengthMessage()
    {
        // Arrange
        var validator = new EditQuizDtoValidator();
        var dto = new EditQuizDto("quiz-code", "Quiz title", null, new string('c', 51), DifficultyLevel.Easy, 30);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Category cannot exceed 50 characters.");
    }

    [Fact]
    public void Validate_UndefinedDifficulty_ReturnsEnumMessage()
    {
        // Arrange
        var validator = new EditQuizDtoValidator();
        var dto = new EditQuizDto("quiz-code", "Quiz title", null, "General", (DifficultyLevel)99, 30);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Invalid difficulty level.");
    }

    [Theory]
    [InlineData(0)]
    [InlineData(121)]
    public void Validate_TimeLimitOutsideAllowedRange_ReturnsRangeMessage(int timeLimitMinutes)
    {
        // Arrange
        var validator = new EditQuizDtoValidator();
        var dto = new EditQuizDto("quiz-code", "Quiz title", null, "General", DifficultyLevel.Easy, timeLimitMinutes);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Time limit must be between 1 and 120 minutes.");
    }

    [Theory]
    [InlineData(1)]
    [InlineData(120)]
    public void Validate_TimeLimitAtAllowedBoundary_IsValid(int timeLimitMinutes)
    {
        // Arrange
        var validator = new EditQuizDtoValidator();
        var dto = new EditQuizDto("quiz-code", "Quiz title", null, "General", DifficultyLevel.Easy, timeLimitMinutes);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.True(result.IsValid);
    }
}
