namespace QuizApp.Application.Exceptions
{
    public sealed class EntityNotFoundException : BaseApplicationException
    {
        public EntityNotFoundException(string entityName, object id)
            : base($"{entityName} with ID '{id}' was not found.")
        {
        }
    }
}
