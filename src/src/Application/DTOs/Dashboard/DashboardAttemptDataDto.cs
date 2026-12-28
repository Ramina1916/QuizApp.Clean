using System;
using System.Collections.Generic;
using System.Text;

namespace QuizApp.Application.DTOs.Dashboard
{
    // Internal DTO used to transfer raw attempt data from Infrastructure to Application.
    // It contains the UserId, which the Application layer will use to enrich the data with a Username.
    public record DashboardAttemptDataDto(
       string QuizTitle,
       string QuizPublicCode,
       string TakerUserId, // The raw ID from the database
       int Score,
       int MaxScore,
       DateTime CompletedAt
   );
}
