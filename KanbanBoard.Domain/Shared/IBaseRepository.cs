namespace KanbanBoard.Domain.Shared;

public interface IBaseRepository<TEntity>
    where TEntity : BaseEntity
{
    Task AddAsync(TEntity entity);

    void Update(TEntity entity);

    void Delete(TEntity entity);

    void Delete(IReadOnlyCollection<TEntity> entities);

    Task<TEntity?> GetByIdAsync(Ulid id);

    Task<List<TEntity>> GetByIdsAsync(IReadOnlyCollection<Ulid> ids);

    Task<List<TEntity>> GetAllAsync();
}
