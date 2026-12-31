
using System.ComponentModel;

namespace QuizApp.Application.DTOs.Shared
{
    // This is what controllers will use to get pagination parameters from query string
    public record PaginationRequest(int PageNumber = 1, int PageSize = 10);
}
