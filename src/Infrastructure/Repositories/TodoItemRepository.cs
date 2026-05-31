using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class TodoItemRepository : ITodoItemRepository
{
    private readonly AppDbContext _context;

    public TodoItemRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<TodoItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.TodoItems
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<TodoItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        return await _context.TodoItems
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<TodoItem>> SearchAsync(string keyword, CancellationToken cancellationToken = default)
    {
        return await _context.TodoItems
            .Where(t => t.Title.Contains(keyword))
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<TodoItem> AddAsync(TodoItem todoItem, CancellationToken cancellationToken = default)
    {
        todoItem.CreatedAt = DateTime.UtcNow;
        todoItem.UpdatedAt = DateTime.UtcNow;
        
        _context.TodoItems.Add(todoItem);
        await _context.SaveChangesAsync(cancellationToken);
        
        return todoItem;
    }

    public async Task<TodoItem> UpdateAsync(TodoItem todoItem, CancellationToken cancellationToken = default)
    {
        todoItem.UpdatedAt = DateTime.UtcNow;
        
        _context.TodoItems.Update(todoItem);
        await _context.SaveChangesAsync(cancellationToken);
        
        return todoItem;
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var todoItem = await GetByIdAsync(id, cancellationToken);
        if (todoItem != null)
        {
            _context.TodoItems.Remove(todoItem);
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
