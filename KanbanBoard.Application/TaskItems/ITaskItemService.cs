using KanbanBoard.Application.Shared;
using KanbanBoard.Domain.TaskItems;

namespace KanbanBoard.Application.TaskItems;

public interface ITaskItemService : IBaseService<TaskItem, TaskItemDto>;