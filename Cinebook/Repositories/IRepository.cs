namespace Cinebook.Repository
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(long id, params string[] includeProperties);

        Task<List<T>> GetAllAsync(params string[] includeProperties);

        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task<int> SaveChangesAsync(); //Utuk save ke db langsung
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }

}
