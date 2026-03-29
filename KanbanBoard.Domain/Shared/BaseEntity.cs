namespace KanbanBoard.Domain.Shared;

public class BaseEntity
{
    public Ulid Id { get; set; } = Ulid.NewUlid();
}

