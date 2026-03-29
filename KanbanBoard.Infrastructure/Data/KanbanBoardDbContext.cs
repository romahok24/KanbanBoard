using KanbanBoard.Domain.Boards;
using KanbanBoard.Domain.Columns;
using KanbanBoard.Domain.TaskItems;
using KanbanBoard.Infrastructure.Data.Converters;
using Microsoft.EntityFrameworkCore;

namespace KanbanBoard.Infrastructure.Data;

internal class KanbanBoardDbContext : DbContext
{
    public DbSet<Board> Boards { get; set; }
    public DbSet<Column> Columns { get; set; }
    public DbSet<TaskItem> Tasks { get; set; }

    protected override void ConfigureConventions(ModelConfigurationBuilder configurationBuilder)
    {
        configurationBuilder
            .Properties<Ulid>()
            .HaveConversion<UlidToStringConverter>();
    }
}
