namespace Shared;

// TODOアイテムの共有モデル
// クライアント（Blazor WebAssembly）とサーバー（ASP.NET Core API）間でデータを共有するために使用
// ドメインモデル（Domain.Entities.TodoItem）とは別に定義して、アーキテクチャの分離を維持
public class TodoItem
{
    public int Id { get; set; }                    // TODOアイテムの一意識別子
    public string Title { get; set; } = string.Empty;  // TODOのタイトル
    public bool IsCompleted { get; set; }          // 完了状態
    public DateTime CreatedAt { get; set; }        // 作成日時
}
