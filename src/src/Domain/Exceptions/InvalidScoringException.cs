namespace QuizApp.Domain.Exceptions
{
    public sealed class InvalidScoringException : DomainException
    {
        public InvalidScoringException() : base("An incorrect answer cannot earn points.")
        {
        }
    }
}
