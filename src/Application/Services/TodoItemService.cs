using Application.Services;
using Domain.Entities;
using Infrastructure.Hubs;
using Infrastructure.Repositories;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace Application.Services;

public class TodoItemService : ITodoItemService
{
    private readonly ITodoItemRepository _repository;
    private readonly ILogger<TodoItemService> _logger;
    private readonly IHubContext<TodoHub> _hubContext;

    public TodoItemService(
        ITodoItemRepository repository,
        ILogger<TodoItemService> logger,
        IHubContext<TodoHub> hubContext)
    {
        _repository = repository;
        _logger = logger;
        _hubContext = hubContext;
    }

    public async Task<IEnumerable<TodoItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting all todo items");
        return await _repository.GetAllAsync(cancellationToken);
    }

    public async Task<TodoItem?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Getting todo item by id: {Id}", id);
        return await _repository.GetByIdAsync(id, cancellationToken);
    }

    public async Task<IEnumerable<TodoItem>> SearchAsync(string keyword, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Searching todo items with keyword: {Keyword}", keyword);
        return await _repository.SearchAsync(keyword, cancellationToken);
    }

    public async Task<TodoItem> CreateAsync(string title, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Creating new todo item with title: {Title}", title);
        
        var todoItem = new TodoItem
        {
            Title = title,
            IsCompleted = false
        };
        
        var result = await _repository.AddAsync(todoItem, cancellationToken);
        await _hubContext.Clients.All.SendAsync("TodoChanged", cancellationToken);
        
        return result;
    }

    public async Task<TodoItem> UpdateAsync(int id, string title, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Updating todo item id: {Id} with title: {Title}", id, title);
        
        var todoItem = await _repository.GetByIdAsync(id, cancellationToken);
        if (todoItem == null)
        {
            _logger.LogWarning("Todo item not found: {Id}", id);
            throw new InvalidOperationException($"Todo item with id {id} not found");
        }
        
        todoItem.Title = title;
        var result = await _repository.UpdateAsync(todoItem, cancellationToken);
        await _hubContext.Clients.All.SendAsync("TodoChanged", cancellationToken);
        return result;
    }

    public async Task ToggleCompleteAsync(int id, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Toggling complete status for todo item id: {Id}", id);
        
        var todoItem = await _repository.GetByIdAsync(id, cancellationToken);
        if (todoItem == null)
        {
            _logger.LogWarning("Todo item not found: {Id}", id);
            throw new InvalidOperationException($"Todo item with id {id} not found");
        }
        
        todoItem.IsCompleted = !todoItem.IsCompleted;
        await _repository.UpdateAsync(todoItem, cancellationToken);
        await _hubContext.Clients.All.SendAsync("TodoChanged", cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Deleting todo item id: {Id}", id);
        await _repository.DeleteAsync(id, cancellationToken);
        await _hubContext.Clients.All.SendAsync("TodoChanged", cancellationToken);
    }
}
