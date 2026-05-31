using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Presentation.Client;

// Blazor WebAssemblyクライアントのエントリーポイント
// アプリケーションの起動設定とサービスの登録を行う

// WebAssemblyホストビルダーの作成
var builder = WebAssemblyHostBuilder.CreateDefault(args);

// ルートコンポーネントの登録
builder.RootComponents.Add<App>("#app");              // メインアプリコンポーネントを#app要素にマウント
builder.RootComponents.Add<HeadOutlet>("head::after"); // ヘッド要素（CSSなど）の管理

// HTTPクライアントの登録（サーバーAPIとの通信用）
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// アプリケーションの実行
await builder.Build().RunAsync();
