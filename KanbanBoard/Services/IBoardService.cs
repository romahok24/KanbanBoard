using KanbanBoard.Models;
using System;

namespace KanbanBoard.Services;


public interface IBoardService
{
    Task<List<Board>> GetAllAsync();
    Task<Board?> GetByIdAsync(Ulid id);
    Task<Board> CreateAsync(string title, string? description);
    Task<Board> UpdateAsync(Ulid id, string title, string? description);
    Task<bool> DeleteAsync(Ulid id);
    
}
