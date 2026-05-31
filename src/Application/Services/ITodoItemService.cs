using Domain.Entities;

namespace Application.Services;

public interface ITodoItemService
{
    Task<IEnumerable<TodoItem>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TodoItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<IEnumerable<TodoItem>> SearchAsync(string keyword, CancellationToken cancellationToken = default);
    Task<TodoItem> CreateAsync(string title, CancellationToken cancellationToken = default);
    Task<TodoItem> UpdateAsync(int id, string title, CancellationToken cancellationToken = default);
    Task ToggleCompleteAsync(int id, CancellationToken cancellationToken = default);
    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
