
namespace QuizApp.Application.DTOs.Shared
{
    public record PagedResult<T>(
        IReadOnlyList<T> Items, // the quizzes in the current page
        int TotalCount, // total number of quizzes in the database
        int PageNumber, // current page number
        int PageSize // number of quizzes per page
        )
    {
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => PageNumber > 1; // return false if we are on the first page, otherwise return true
        public bool HasNextPage => PageNumber < TotalPages; // return false if we are on the last page, otherwise return true
    }
}
