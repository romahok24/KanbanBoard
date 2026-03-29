using KanbanBoard.Domain.TaskItems;
using KanbanBoard.Infrastructure.Data.Repositories.Shared;

namespace KanbanBoard.Infrastructure.Data.Repositories;

internal class TaskItemRepository(KanbanBoardDbContext dbContext)
    : BaseRepository<TaskItem>(dbContext), ITaskItemRepository;
