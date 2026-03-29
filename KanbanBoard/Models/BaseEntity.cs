namespace KanbanBoard.Models;

public class BaseEntity
{
    public Ulid Id { get; set; } = Ulid.NewUlid();
}
