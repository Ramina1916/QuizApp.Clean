namespace QuizApp.Domain.Exceptions
{
    public sealed class DuplicateCorrectAnswerException: DomainException
    {
        public DuplicateCorrectAnswerException() : base("Only one correct answer allowed for this type.")
        {
        }
    }

}
