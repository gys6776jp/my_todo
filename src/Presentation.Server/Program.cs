using Application.Services;
using Domain.Entities;
using Infrastructure.Data;
using Infrastructure.Hubs;
using Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

// ASP.NET Core Web APIサーバーのエントリーポイント
// Blazor WebAssemblyクライアントの静的ファイル配信とSignalR Hubを提供

var builder = WebApplication.CreateBuilder(args);

// サービスの登録
builder.Services.AddControllers();                    // APIコントローラーの有効化

// データベース設定
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));           // PostgreSQLを使用

// SignalRの有効化（リアルタイム通信）
builder.Services.AddSignalR();

// リポジトリパターンのDI登録
builder.Services.AddScoped<ITodoItemRepository, TodoItemRepository>();

// サービス層のDI登録
builder.Services.AddScoped<ITodoItemService, TodoItemService>();

// CORS設定（クロスオリジンリソースシェアリング）
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()              // すべてのオリジンを許可
              .AllowAnyMethod()              // すべてのHTTPメソッドを許可
              .AllowAnyHeader();             // すべてのヘッダーを許可
    });
});

var app = builder.Build();

// データベースマイグレーションの自動適用
using (var scope = app.Services.CreateScope())
{
    try
    {
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        dbContext.Database.Migrate();
        Console.WriteLine("[DATABASE] マイグレーション適用成功");
    }
    catch (Exception ex)
    {
        Console.WriteLine($"[DATABASE] マイグレーションエラー: {ex.Message}");
        Console.WriteLine($"[DATABASE] スタックトレース: {ex.StackTrace}");
        throw;
    }
}

// HTTPリクエストパイプラインの設定
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseCors("AllowAll");                          // CORSミドルウェアの適用
app.UseStaticFiles(new StaticFileOptions         // 静的ファイル配信設定
{
    FileProvider = new Microsoft.Extensions.FileProviders.PhysicalFileProvider(
        Path.Combine(Directory.GetCurrentDirectory(), "wwwroot")),  // wwwrootフォルダから配信
    RequestPath = ""                            // ルートパスから配信
});
app.UseRouting();                                // ルーティングの有効化
app.UseAuthorization();                         // 認証ミドルウェア

// エンドポイントのマッピング
app.MapControllers();                           // APIコントローラーのルーティング
app.MapHub<TodoHub>("/todoHub");                // SignalR Hubのエンドポイント

// SPAルーティングのフォールバック設定（Blazor WebAssembly用）
app.MapFallbackToFile("index.html");

app.Run();
