using Application.Services;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Shared;

namespace Presentation.Server.Controllers;

// TODOアイテムのREST APIコントローラー
// HTTP APIを通じてTODOのCRUD操作と検索を提供
[ApiController]
[Route("api/[controller]")]
public class TodoController : ControllerBase
{
    private readonly ITodoItemService _todoItemService;

    // コンストラクタでサービスをDI（依存性注入）
    public TodoController(ITodoItemService todoItemService)
    {
        _todoItemService = todoItemService;
    }

    // GET: api/todo - 全てのTODOを取得
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Shared.TodoItem>>> GetAll(CancellationToken cancellationToken)
    {
        var todos = await _todoItemService.GetAllAsync(cancellationToken);
        var sharedTodos = todos.Select(MapToShared).ToList();  // ドメインモデルから共有モデルに変換
        return Ok(sharedTodos);
    }

    // GET: api/todo/{id} - 指定IDのTODOを取得
    [HttpGet("{id}")]
    public async Task<ActionResult<Shared.TodoItem>> GetById(int id, CancellationToken cancellationToken)
    {
        var todo = await _todoItemService.GetByIdAsync(id, cancellationToken);
        if (todo == null)
        {
            return NotFound();  // 見つからない場合は404を返す
        }
        return Ok(MapToShared(todo));
    }

    // POST: api/todo - 新しいTODOを作成
    [HttpPost]
    public async Task<ActionResult<Shared.TodoItem>> Create([FromBody] CreateTodoRequest request, CancellationToken cancellationToken)
    {
        var todo = await _todoItemService.CreateAsync(request.Title, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = todo.Id }, MapToShared(todo));  // 201 Createdを返す
    }

    // PUT: api/todo/{id} - TODOを更新
    [HttpPut("{id}")]
    public async Task<ActionResult<Shared.TodoItem>> Update(int id, [FromBody] UpdateTodoRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var todo = await _todoItemService.UpdateAsync(id, request.Title, cancellationToken);
            return Ok(MapToShared(todo));
        }
        catch (InvalidOperationException)
        {
            return NotFound();  // 更新対象が見つからない場合は404を返す
        }
    }

    // PATCH: api/todo/{id}/toggle - TODOの完了状態を切り替え
    [HttpPatch("{id}/toggle")]
    public async Task<IActionResult> ToggleComplete(int id, CancellationToken cancellationToken)
    {
        try
        {
            await _todoItemService.ToggleCompleteAsync(id, cancellationToken);
            return NoContent();  // 204 No Contentを返す
        }
        catch (InvalidOperationException)
        {
            return NotFound();  // 対象が見つからない場合は404を返す
        }
    }

    // DELETE: api/todo/{id} - TODOを削除
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await _todoItemService.DeleteAsync(id, cancellationToken);
        return NoContent();  // 204 No Contentを返す
    }

    // GET: api/todo/search?keyword=xxx - TODOを検索
    [HttpGet("search")]
    public async Task<ActionResult<IEnumerable<Shared.TodoItem>>> Search([FromQuery] string keyword, CancellationToken cancellationToken)
    {
        var todos = await _todoItemService.SearchAsync(keyword, cancellationToken);
        var sharedTodos = todos.Select(MapToShared).ToList();  // ドメインモデルから共有モデルに変換
        return Ok(sharedTodos);
    }

    // ドメインモデル（Domain.Entities.TodoItem）から共有モデル（Shared.TodoItem）へのマッピング
    // クライアントとサーバー間でデータを共有するために使用
    private static Shared.TodoItem MapToShared(Domain.Entities.TodoItem domainTodo)
    {
        return new Shared.TodoItem
        {
            Id = domainTodo.Id,
            Title = domainTodo.Title,
            IsCompleted = domainTodo.IsCompleted,
            CreatedAt = domainTodo.CreatedAt
        };
    }
}

// TODO作成リクエストDTO
public record CreateTodoRequest(string Title);

// TODO更新リクエストDTO
public record UpdateTodoRequest(string Title);
