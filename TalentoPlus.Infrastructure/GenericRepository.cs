namespace TalentoPlus.Infrastructure;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly AppBbContext _context;

    public GenericRepository(AppBbContext context)
    {
        _context = context; 
    }

    public IQueryable<T> Query()
    {
        return _context.Set<T>().AsQueryable();
    }

    public async Task<T> GetByAsync(int id)
    {
        try
        {
            return await _context.Set<T>().FindAsync(id);
        }
        catch (Exception ex)
        {
            throw new RepositoryException($"Error fetching entity {typeof(T).Name} with ID {id}.", ex);
        }
    }

    public async Task<IReadOnlyList<T>> GeAllAsync()
    {
        try
        {
            return await _context.Set<T>().ToListAsync();
            }
        catch (Exception ex)
        {
            throw new RepositoryException($"Error adding entity of type {typeof(T).Name}.", ex);
        }
    }

    public void Update(T entity)
    {
        try
        {
            _context.Set<T>()Update(entity);
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            throw new RepositoryException($"Error updating entity of type {typeof(T).Name}.", ex);
        }
    }
    public void Delete(T entity)
    {
        try
        {
            _context.Set<T>().Remove(entity);
            _context.SaveChanges(); // Persiste el cambio
        }
        catch (Exception ex)
        {
            throw new RepositoryException($"Error deleting entity of type {typeof(T).Name}.", ex);
        }
    }
}