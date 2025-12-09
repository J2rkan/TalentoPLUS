namespace TalentoPlus.Domain.Entities;

public interface IGenericRepository<T>  where T : class

{
    Task<T> GetIdAsync(int Id);
    Task<IReadOnlyList<T>> GetAllAsync();

    IQueryable<T> Query();

    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);

}