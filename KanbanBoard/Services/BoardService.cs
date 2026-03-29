using KanbanBoard.Data;
using KanbanBoard.Models;
using Microsoft.EntityFrameworkCore;


namespace KanbanBoard.Services;

public class BoardService: IBoardService
{
    private readonly AppDbContext _context;

    public BoardService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Board>> GetAllAsync()
    {
        return await _context.Boards.ToListAsync();
    }

    public async Task<Board?> GetByIdAsync(Ulid id)
    {
        // МАГИЯ EF CORE: метод .Include() говорит базе: 
        // "Найди доску, а заодно сделай JOIN и подтяни все её колонки!"
        return await _context.Boards
            .Include(b => b.Columns)
            .FirstOrDefaultAsync(b => b.Id == id);
    }

    public async Task<Board> CreateAsync(string title, string? description)
    {
        var board = new Board { Title = title, Description = description };
        _context.Boards.Add(board);
        await _context.SaveChangesAsync();
        return board;
    }

    public async Task<Board?> UpdateAsync(Ulid id, string title, string? description)
    {
        // Сначала ищем доску в базе
        var board = await _context.Boards.FirstOrDefaultAsync(b => b.Id == id);

        if (board == null) return null; // Если не нашли, возвращаем null

        // Обновляем свойства
        board.Title = title;
        board.Description = description;

        // Сохраняем. EF Core сам поймет, что поля изменились, и сгенерирует SQL UPDATE
        await _context.SaveChangesAsync();
        return board;
    }

    public async Task<bool> DeleteAsync(Ulid id)
    {
        var board = await _context.Boards.FirstOrDefaultAsync(b => b.Id == id);

        if (board == null) return false;

        // Помечаем на удаление и коммитим транзакцию (сгенерирует SQL DELETE)
        _context.Boards.Remove(board);
        await _context.SaveChangesAsync();
        return true;
    }
}
