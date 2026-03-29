using KanbanBoard.Domain.Columns;
using KanbanBoard.Domain.Shared;

namespace KanbanBoard.Domain.TaskItems;

public sealed class TaskItem : BaseEntity
{
    private TaskItem() { }

    public string Title { get; private set; }

    public string? Description { get; private set; }

    public DateTime CreatedAt { get; private set; } = DateTime.UtcNow;

    public Ulid ColumnId { get; private set; }
    public Column? Column { get; private set; }

    public static TaskItem Create(
        string title,
        string? description,
        DateTime createdAt,
        Ulid columnId)
    {
        return new()
        {
            Title = title,
            Description = description,
            CreatedAt = createdAt,
            ColumnId = columnId
        };
    }

    public void Update(
        string title,
        string? description,
        DateTime createdAt,
        Ulid columnId)
    {
        Title = title;
        Description = description;
        CreatedAt = createdAt;
        ColumnId = columnId;
    }

    public void ChangeTitle(string title)
    {
        Title = title;
    }
}
