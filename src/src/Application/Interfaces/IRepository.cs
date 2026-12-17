namespace QuizApp.Application.Interfaces
{
    // common behaviours that the repositories have
    public interface IRepository<TEntity> where TEntity : class
    {
        IQueryable<TEntity> GetAll();

        Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

        void Add(TEntity entity);

        void Remove(TEntity entity);

    }
}
