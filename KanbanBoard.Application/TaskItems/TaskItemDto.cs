namespace KanbanBoard.Application.TaskItems;

public record TaskItemDto(
    Ulid Id,
    string Title,
    string? Description,
    DateTime CreatedAt,
    Ulid ColumnId);
