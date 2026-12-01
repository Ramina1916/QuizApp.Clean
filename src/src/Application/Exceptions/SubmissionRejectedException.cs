namespace QuizApp.Application.Exceptions
{
    public sealed class SubmissionRejectedException : BaseApplicationException
    {
        public SubmissionRejectedException(string message)
            : base(message)
        {
        }
    }
}
