using KanbanBoard.Domain.Shared;

namespace KanbanBoard.Application.Shared;

public interface IBaseService<TEntity, TDto>
    where TEntity : BaseEntity
{
    Task CreateAsync(TDto dto);

    Task UpdateAsync(TDto dto);

    Task DeleteAsync(Ulid id);

    Task DeleteAsync(IReadOnlyCollection<Ulid> ids);

    Task<TDto> GetAsync(Ulid id);

    Task<List<TDto>> GetAll();
}
