using Microsoft.EntityFrameworkCore;
using SoccerElite.Data.Repositories.Abstract;
using SoccerElite.Entities.Abstract;
using System.Linq.Expressions;

namespace SoccerElite.Data.Repositories.Concrete;

public class Repository<T> : IRepository<T> where T : BaseEntity, new()
{
    protected readonly AppDbContext _context;

    public Repository(AppDbContext context)
    {
        _context = context;
    }

    public IQueryable<T> GetQueryable()
    {
        return _context.Set<T>().AsQueryable();
    }
    
    public async Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? expression = null)
    {
        return expression == null 
            ? await _context.Set<T>().ToListAsync() 
            : await _context.Set<T>().Where(expression).ToListAsync();
    }

    public async Task AddAsync(T entity)
    {
        await _context.Set<T>().AddAsync(entity);
    }

    public async Task AddRangeAsync(IEnumerable<T> entities)
    {
        await _context.Set<T>().AddRangeAsync(entities);
    }
    
    public async Task<bool> AnyAsync(Expression<Func<T, bool>> expression)
    {
        return await _context.Set<T>().AnyAsync(expression);
    }

    public async Task<int> CountAsync(System.Linq.Expressions.Expression<Func<T, bool>> filter)
    {
        return await _context.Set<T>().CountAsync(filter);
    }

    public async Task<T?> GetAsync(Expression<Func<T, bool>> expression)
    {
        return await _context.Set<T>().FirstOrDefaultAsync(expression);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}