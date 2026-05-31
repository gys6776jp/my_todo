using Microsoft.AspNetCore.SignalR;

namespace Infrastructure.Hubs;

public class TodoHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        Console.WriteLine($"[SIGNALR] Client connected: {Context.ConnectionId}");
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        Console.WriteLine($"[SIGNALR] Client disconnected: {Context.ConnectionId}, Exception: {exception?.Message}");
        await base.OnDisconnectedAsync(exception);
    }

    public async Task NotifyTodoChanged()
    {
        Console.WriteLine($"[SIGNALR] NotifyTodoChanged called by: {Context.ConnectionId}");
        await Clients.All.SendAsync("TodoChanged");
    }
}
