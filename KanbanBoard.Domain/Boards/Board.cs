using KanbanBoard.Domain.Columns;
using KanbanBoard.Domain.Shared;

namespace KanbanBoard.Domain.Boards;

public class Board : BaseEntity
{
    public required string Title { get; set; }

    public string? Description { get; set; }

    public List<Column> Columns { get; set; } = [];
}
