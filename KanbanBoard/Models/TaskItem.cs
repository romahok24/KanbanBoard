namespace KanbanBoard.Models;

public class TaskItem : BaseEntity
{
    public required string Title { get; set; }
    public string? Description { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Ulid ColumnId { get; set; }
    public Column? Column { get; set; }
}
