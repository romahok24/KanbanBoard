using KanbanBoard.Domain.Shared;
using Microsoft.EntityFrameworkCore;

namespace KanbanBoard.Infrastructure.Data.Repositories.Shared;

internal class BaseRepository<TEntity>(KanbanBoardDbContext dbContext)
    : IBaseRepository<TEntity>
    where TEntity : BaseEntity
{
    protected readonly DbSet<TEntity> _dbSet = dbContext.Set<TEntity>();

    public async Task AddAsync(TEntity entity)
    {
        await _dbSet.AddAsync(entity);
    }

    public void Delete(TEntity entity)
    {
        _dbSet.Remove(entity);
    }

    public void Delete(IReadOnlyCollection<TEntity> entities)
    {
        _dbSet.RemoveRange(entities);
    }

    public async Task<List<TEntity>> GetAllAsync()
    {
        return await _dbSet.ToListAsync();
    }

    public async Task<TEntity?> GetByIdAsync(Ulid id)
    {
        return await _dbSet.SingleOrDefaultAsync(x => x.Id == id);
    }

    public async Task<List<TEntity>> GetByIdsAsync(IReadOnlyCollection<Ulid> ids)
    {
        return await _dbSet
            .Where(x => ids.Contains(x.Id))
            .ToListAsync();
    }

    public void Update(TEntity entity)
    {
        _dbSet.Update(entity);
    }
}
