using Microsoft.EntityFrameworkCore;
using TalentoPlus.Domain.Entities;
using TalentoPlus.Infrastructure.Persistence;
using TalentoPlus.Infrastructure.Exceptions;

namespace TalentoPlus.Infrastructure;

public class GenericRepository<T> : IGenericRepository<T> where T : class
{
    protected readonly AppDbContext _context;

    public GenericRepository(AppDbContext context)
    {
        _context = context; 
    }

    public IQueryable<T> Query()
    {
        return _context.Set<T>().AsQueryable();
    }

    public async Task<T> GetIdAsync(int id)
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

    public async Task<IReadOnlyList<T>> GetAllAsync()
    {
        try
        {
            return await _context.Set<T>().ToListAsync();
        }
        catch (Exception ex)
        {
            throw new RepositoryException($"Error fetching all entities of type {typeof(T).Name}.", ex);
        }
    }

    public async Task AddAsync(T entity)
    {
        try
        {
            await _context.Set<T>().AddAsync(entity);
            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            throw new RepositoryException($"Error adding entity of type {typeof(T).Name}.", ex);
        }
    }

    public async Task<T> GetByIdAsync(int id)
    {
        return await GetIdAsync(id);
    }

    public async Task UpdateAsync(T entity)
    {
        Update(entity);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var entity = await GetIdAsync(id);
        if (entity != null)
        {
            Delete(entity);
            await _context.SaveChangesAsync();
        }
    }

    public void Update(T entity)
    {
        try
        {
            _context.Set<T>().Update(entity);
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
            _context.SaveChanges();
        }
        catch (Exception ex)
        {
            throw new RepositoryException($"Error deleting entity of type {typeof(T).Name}.", ex);
        }
    }
}