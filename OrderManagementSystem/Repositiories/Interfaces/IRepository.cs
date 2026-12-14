namespace OrderManagementSystem.Repositiories.Interfaces
{
    interface IRepository<T>
    {
        Task<T> GetByIdAsync(int id, CancellationToken cancellationToken);
        Task<IEnumerable<T>> GetAllAsync(); //retrieving a collection
        Task Add(T value, CancellationToken cancellationToken);
        Task Update(T value, CancellationToken cancellationToken);
        Task Remove(int id, CancellationToken cancellationToken);
    }
}
