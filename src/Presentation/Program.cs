using Application.Services;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Hubs;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Presentation.Components;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddHubOptions(options =>
    {
        // 最大メッセージサイズを増やす (例: 10MBに設定)
        options.MaximumReceiveMessageSize = 10 * 1024 * 1024;
        // 詳細エラーを有効化
        options.DisableImplicitFromServicesParameters = false;
        options.EnableDetailedErrors = true;
    });

// Database
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));

// SignalR
builder.Services.AddSignalR();

// Repository
builder.Services.AddScoped<ITodoItemRepository, TodoItemRepository>();

// Service
builder.Services.AddScoped<ITodoItemService, TodoItemService>();

var app = builder.Build();

// Auto-apply database migrations
using (var scope = app.Services.CreateScope())
{
    try
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        dbContext.Database.Migrate();
        Console.WriteLine("[DATABASE] Migrations applied successfully");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[DATABASE] Migration error: {ex.Message}");
        Console.WriteLine($"[DATABASE] Stack trace: {ex.StackTrace}");
        throw;
    }
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

// app.UseHttpsRedirection(); // Disabled for Docker HTTP environment

app.UseStaticFiles();
app.UseAntiforgery();

// Add middleware logging
app.Use(async (context, next) =>
{
    Console.WriteLine($"[MIDDLEWARE] Request: {context.Request.Method} {context.Request.Path}");
    try
    {
        await next();
        Console.WriteLine($"[MIDDLEWARE] Response: {context.Response.StatusCode}");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[MIDDLEWARE] Exception: {ex.Message}");
        throw;
    }
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.MapHub<TodoHub>("/todoHub");

app.Run();
