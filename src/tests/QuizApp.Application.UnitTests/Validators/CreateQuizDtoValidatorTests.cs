using QuizApp.Application.DTOs.Quiz;
using QuizApp.Application.Validators;
using QuizApp.Domain.Enums;

namespace QuizApp.Application.UnitTests.Validators;

public class CreateQuizDtoValidatorTests
{
    [Fact]
    public void Validate_ValidQuiz_IsValid()
    {
        // Arrange
        var validator = new CreateQuizDtoValidator();
        var dto = new CreateQuizDto("Quiz title", null, "General", DifficultyLevel.Medium, 30);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_EmptyTitle_ReturnsRequiredMessage()
    {
        // Arrange
        var validator = new CreateQuizDtoValidator();
        var dto = new CreateQuizDto(string.Empty, null, "General", DifficultyLevel.Medium, 30);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Title is required.");
    }

    [Fact]
    public void Validate_TitleLongerThanMaximumLength_ReturnsLengthMessage()
    {
        // Arrange
        var validator = new CreateQuizDtoValidator();
        var dto = new CreateQuizDto(new string('t', 201), null, "General", DifficultyLevel.Medium, 30);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Title cannot exceed 200 characters.");
    }

    [Fact]
    public void Validate_EmptyCategory_ReturnsRequiredMessage()
    {
        // Arrange
        var validator = new CreateQuizDtoValidator();
        var dto = new CreateQuizDto("Quiz title", null, string.Empty, DifficultyLevel.Medium, 30);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Category is required.");
    }

    [Fact]
    public void Validate_CategoryLongerThanMaximumLength_ReturnsLengthMessage()
    {
        // Arrange
        var validator = new CreateQuizDtoValidator();
        var dto = new CreateQuizDto("Quiz title", null, new string('c', 51), DifficultyLevel.Medium, 30);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Title cannot exceed 50 characters.");
    }

    [Fact]
    public void Validate_UndefinedDifficulty_ReturnsEnumMessage()
    {
        // Arrange
        var validator = new CreateQuizDtoValidator();
        var dto = new CreateQuizDto("Quiz title", null, "General", (DifficultyLevel)99, 30);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Invalid difficulty level.");
    }

    [Fact]
    public void Validate_TimeLimitBelowMinimum_ReturnsRangeMessage()
    {
        // Arrange
        var validator = new CreateQuizDtoValidator();
        var dto = new CreateQuizDto("Quiz title", null, "General", DifficultyLevel.Medium, 0);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Time limit must be between 1 and 120 minutes.");
    }

    [Fact]
    public void Validate_TimeLimitAboveMaximum_ReturnsRangeMessage()
    {
        // Arrange
        var validator = new CreateQuizDtoValidator();
        var dto = new CreateQuizDto("Quiz title", null, "General", DifficultyLevel.Medium, 121);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Time limit must be between 1 and 120 minutes.");
    }

    [Theory]
    [InlineData(1)]
    [InlineData(120)]
    public void Validate_TimeLimitAtInclusiveBoundaries_IsValid(int timeLimitMinutes)
    {
        // Arrange
        var validator = new CreateQuizDtoValidator();
        var dto = new CreateQuizDto("Quiz title", null, "General", DifficultyLevel.Medium, timeLimitMinutes);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.True(result.IsValid);
    }
}
