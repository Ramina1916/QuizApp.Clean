namespace QuizApp.Domain.Exceptions
{
    public sealed class AttemptAlreadyCompletedException : DomainException
    {
        public AttemptAlreadyCompletedException() : base("The attempt has already been completed.")
        {
        }
    }
}
