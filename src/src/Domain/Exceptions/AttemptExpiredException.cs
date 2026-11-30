namespace QuizApp.Domain.Exceptions
{
    public sealed class AttemptExpiredException : DomainException
    {
        public AttemptExpiredException() : base("The attempt has expired and cannot be completed.")
        {
        }
    }
}
