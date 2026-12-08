using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Features.Tasks.CreateTask;
using TaskManager.Application.Features.Tasks.DeleteTask;
using TaskManager.Application.Features.Tasks.GetTaskById;
using TaskManager.Application.Features.Tasks.GetTasks;
using TaskManager.Application.Features.Tasks.UpdateTask;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces.Messaging;

namespace TaskManager.Api.Controllers;

public sealed record CreateTaskRequest(string Title, string? Description, DateTime? DueDate);

public sealed record UpdateTaskRequest(string Title, string? Description, DateTime? DueDate, TaskItemStatus Status);

[ApiController]
[Authorize]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly IDispatcher _dispatcher;

    public TasksController(IDispatcher dispatcher)
    {
        _dispatcher = dispatcher;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();

        return Ok(await _dispatcher.QueryAsync(new GetTasksQuery(userId), ct));
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();

        var result = await _dispatcher.QueryAsync(new GetTaskByIdQuery(id, userId), ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(new { message = result.Error });
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskRequest request, CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();

        var result = await _dispatcher.SendAsync(
            new CreateTaskCommand(userId, request.Title, request.Description, request.DueDate), ct);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
            : BadRequest(new { message = result.Error });
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateTaskRequest request, CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();

        var result = await _dispatcher.SendAsync(
            new UpdateTaskCommand(id, userId, request.Title, request.Description, request.DueDate, request.Status), ct);

        if (result.IsSuccess) return Ok(result.Value);

        return result.Error == "Tarea no encontrada."
            ? NotFound(new { message = result.Error })
            : BadRequest(new { message = result.Error });
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        if (!TryGetUserId(out var userId)) return Unauthorized();

        var result = await _dispatcher.SendAsync(new DeleteTaskCommand(id, userId), ct);
        return result.IsSuccess ? NoContent() : NotFound(new { message = result.Error });
    }

    // El token trae dos claims NameIdentifier (el "sub" con el username y el Id real): se toma el que es Guid.
    private bool TryGetUserId(out Guid userId)
    {
        userId = Guid.Empty;

        foreach (var claim in User.FindAll(ClaimTypes.NameIdentifier))
        {
            if (Guid.TryParse(claim.Value, out userId))
                return true;
        }

        return false;
    }
}
