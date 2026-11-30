namespace QuizApp.Domain.Exceptions
{
    public sealed class AttemptNotExpiredException : DomainException
    {
        public AttemptNotExpiredException() : base("The attempt has not expired.")
        {
        }
    }
}
