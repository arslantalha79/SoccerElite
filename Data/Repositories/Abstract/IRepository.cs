using System.Linq.Expressions;
using SoccerElite.Entities.Abstract;

namespace SoccerElite.Data.Repositories.Abstract;

public interface IRepository<T> where T : BaseEntity, new()
{
    Task<List<T>> GetAllAsync(Expression<Func<T, bool>>? expression = null);
    IQueryable<T> GetQueryable();
    Task AddAsync(T entity);
    Task AddRangeAsync(IEnumerable<T> entities);
    Task<bool> AnyAsync(Expression<Func<T, bool>> expression);
    Task<T?> GetAsync(Expression<Func<T, bool>> expression);
    Task<int> CountAsync(System.Linq.Expressions.Expression<Func<T, bool>> filter);
    Task SaveChangesAsync();
}