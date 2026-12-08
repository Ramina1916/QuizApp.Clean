using QuizApp.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace QuizApp.Application.DTOs.Quiz
{
    public record EditQuestionDto
    (
        int Id,
        string QuizPublicCode,
        string Text,
        QuestionType QuestionType,
        int Points,
        List<OptionSlotDto> Options
    );
}
