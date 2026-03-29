using KanbanBoard.Domain.TaskItems;

namespace KanbanBoard.Application.TaskItems;

internal class TaskItemService(ITaskItemRepository taskItemRepository) : ITaskItemService
{
    public async Task CreateAsync(TaskItemDto dto)
    {
        var entity = TaskItem.Create(
            dto.Title,
            dto.Description,
            dto.CreatedAt,
            dto.ColumnId);

        await taskItemRepository.AddAsync(entity);
    }

    public async Task DeleteAsync(Ulid id)
    {
        var entity = await taskItemRepository.GetByIdAsync(id);

        if (entity is null)
        {
            throw new Exception("entity is null");
        }

        taskItemRepository.Delete(entity);
    }

    public async Task DeleteAsync(IReadOnlyCollection<Ulid> ids)
    {
        var entities = await taskItemRepository.GetByIdsAsync(ids);

        if (entities is { Count: 0 })
        {
            throw new Exception("entity is null");
        }

        taskItemRepository.Delete(entities);
    }

    public async Task<List<TaskItemDto>> GetAll()
    {
        var entities = await taskItemRepository.GetAllAsync();

        return entities
            .Select(x => new TaskItemDto(
                x.Id,
                x.Title,
                x.Description,
                x.CreatedAt,
                x.ColumnId))
            .ToList();
    }

    public async Task<TaskItemDto> GetAsync(Ulid id)
    {
        var entity = await taskItemRepository.GetByIdAsync(id);

        if (entity is null)
        {
            throw new Exception("entity is null");
        }

        return new TaskItemDto(
            entity.Id,
            entity.Title,
            entity.Description,
            entity.CreatedAt,
            entity.ColumnId);
    }

    public async Task UpdateAsync(TaskItemDto dto)
    {
        var entity = await taskItemRepository.GetByIdAsync(dto.Id);

        if (entity is null)
        {
            throw new Exception("entity is null");
        }

        entity.Update(
            dto.Title,
            dto.Description,
            dto.CreatedAt,
            dto.ColumnId);

        taskItemRepository.Update(entity);
    }
}
