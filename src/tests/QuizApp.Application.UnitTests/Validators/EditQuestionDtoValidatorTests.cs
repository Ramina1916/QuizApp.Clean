using QuizApp.Application.DTOs.Quiz;
using QuizApp.Application.Validators;
using QuizApp.Domain.Enums;

namespace QuizApp.Application.UnitTests.Validators;

public class EditQuestionDtoValidatorTests
{
    [Fact]
    public void Validate_MultipleChoiceWithTwoOptionsAndOneCorrectAnswer_IsValid()
    {
        // Arrange
        var validator = new EditQuestionDtoValidator();
        var dto = new EditQuestionDto(
            1,
            "quiz-code",
            "Question text",
            QuestionType.MultipleChoice,
            1,
            [new OptionSlotDto("First option", true), new OptionSlotDto("Second option", false)]);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.True(result.IsValid);
    }

    [Fact]
    public void Validate_EmptyText_ReturnsRequiredMessage()
    {
        // Arrange
        var validator = new EditQuestionDtoValidator();
        var dto = new EditQuestionDto(1, "quiz-code", string.Empty, QuestionType.Unspecified, 1, []);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Question text is required.");
    }

    [Fact]
    public void Validate_TextLongerThanMaximumLength_ReturnsLengthError()
    {
        // Arrange
        var validator = new EditQuestionDtoValidator();
        var dto = new EditQuestionDto(1, "quiz-code", new string('q', 1001), QuestionType.Unspecified, 1, []);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.Contains(result.Errors, error => error.PropertyName == nameof(EditQuestionDto.Text));
    }

    [Fact]
    public void Validate_ZeroPoints_ReturnsGreaterThanError()
    {
        // Arrange
        var validator = new EditQuestionDtoValidator();
        var dto = new EditQuestionDto(1, "quiz-code", "Question text", QuestionType.Unspecified, 0, []);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Point must be greater than 0.");
    }

    [Fact]
    public void Validate_UndefinedQuestionType_ReturnsEnumError()
    {
        // Arrange
        var validator = new EditQuestionDtoValidator();
        var dto = new EditQuestionDto(1, "quiz-code", "Question text", (QuestionType)99, 1, []);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Invalid question type.");
    }

    [Fact]
    public void Validate_NullOptions_ReturnsNullAndQuestionSpecificErrors()
    {
        // Arrange
        var validator = new EditQuestionDtoValidator();
        var dto = new EditQuestionDto(1, "quiz-code", "Question text", QuestionType.MultipleChoice, 1, null!);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Options cannot be null.");
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Multiple Choice requires at least two valid options.");
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Multiple Choice must have exactly ONE correct answer.");
    }

    [Fact]
    public void Validate_NullOptionEntry_ReturnsEntryErrorAndIgnoresEntryInCounts()
    {
        // Arrange
        var validator = new EditQuestionDtoValidator();
        var dto = new EditQuestionDto(1, "quiz-code", "Question text", QuestionType.MultipleChoice, 1,
            [null!, new OptionSlotDto("Only option", true)]);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Options cannot contain null entries.");
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Multiple Choice requires at least two valid options.");
    }

    [Fact]
    public void Validate_MultipleChoiceWithFewerThanTwoNonemptyOptions_ReturnsOptionCountError()
    {
        // Arrange
        var validator = new EditQuestionDtoValidator();
        var dto = new EditQuestionDto(1, "quiz-code", "Question text", QuestionType.MultipleChoice, 1,
            [new OptionSlotDto(" ", true), new OptionSlotDto("Second option", false)]);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Multiple Choice requires at least two valid options.");
    }

    [Fact]
    public void Validate_MultipleChoiceWithNoCorrectAnswers_ReturnsCorrectAnswerError()
    {
        // Arrange
        var validator = new EditQuestionDtoValidator();
        var dto = new EditQuestionDto(1, "quiz-code", "Question text", QuestionType.MultipleChoice, 1,
            [new OptionSlotDto("First option", false), new OptionSlotDto("Second option", false)]);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Multiple Choice must have exactly ONE correct answer.");
    }

    [Fact]
    public void Validate_MultipleChoiceWithMultipleCorrectAnswers_ReturnsCorrectAnswerError()
    {
        // Arrange
        var validator = new EditQuestionDtoValidator();
        var dto = new EditQuestionDto(1, "quiz-code", "Question text", QuestionType.MultipleChoice, 1,
            [new OptionSlotDto("First option", true), new OptionSlotDto("Second option", true)]);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Multiple Choice must have exactly ONE correct answer.");
    }

    [Fact]
    public void Validate_ShortAnswerWithoutNonemptyOption_ReturnsAcceptableAnswerError()
    {
        // Arrange
        var validator = new EditQuestionDtoValidator();
        var dto = new EditQuestionDto(1, "quiz-code", "Question text", QuestionType.ShortAnswer, 1,
            [new OptionSlotDto("  ", false)]);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "Short Answer requires at least one acceptable answer.");
    }

    [Fact]
    public void Validate_ShortAnswerWithAcceptableText_DoesNotReturnShortAnswerError()
    {
        // Arrange
        var validator = new EditQuestionDtoValidator();
        var dto = new EditQuestionDto(1, "quiz-code", "Question text", QuestionType.ShortAnswer, 1,
            [new OptionSlotDto("Acceptable answer", false)]);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.DoesNotContain(result.Errors, error => error.ErrorMessage == "Short Answer requires at least one acceptable answer.");
    }

    [Fact]
    public void Validate_TrueFalseWithoutExactlyOneCorrectAnswer_ReturnsCorrectAnswerError()
    {
        // Arrange
        var validator = new EditQuestionDtoValidator();
        var dto = new EditQuestionDto(1, "quiz-code", "Question text", QuestionType.TrueFalse, 1,
            [new OptionSlotDto("True", false), new OptionSlotDto("False", false)]);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.Contains(result.Errors, error => error.ErrorMessage == "True/False must have exactly one correct answer.");
    }

    [Fact]
    public void Validate_TrueFalseWithOneCorrectAnswer_DoesNotReturnCorrectAnswerError()
    {
        // Arrange
        var validator = new EditQuestionDtoValidator();
        var dto = new EditQuestionDto(1, "quiz-code", "Question text", QuestionType.TrueFalse, 1,
            [new OptionSlotDto("True", true), new OptionSlotDto("False", false)]);

        // Act
        var result = validator.Validate(dto);

        // Assert
        Assert.DoesNotContain(result.Errors, error => error.ErrorMessage == "True/False must have exactly one correct answer.");
    }
}
