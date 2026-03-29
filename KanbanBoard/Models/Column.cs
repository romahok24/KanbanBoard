namespace KanbanBoard.Models;

public class Column: BaseEntity
{
    public required string Title { get; set; }

    public int Order { get; set; }

    public Ulid BoardId { get; set; } 
    public Board? Board { get; set; }

    public List<TaskItem> Tasks { get; set; } = [];
}
