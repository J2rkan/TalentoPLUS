namespace TalentoPlus.Domain.Entities;

public interface IGenericRepository<T>  where T : class

{
    Task<T> GetIdAsync(int Id);
    Task<T> GetByIdAsync(int id);
    Task<IReadOnlyList<T>> GetAllAsync();

    IQueryable<T> Query();

    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(int id);
    void Update(T entity);
    void Delete(T entity);

}