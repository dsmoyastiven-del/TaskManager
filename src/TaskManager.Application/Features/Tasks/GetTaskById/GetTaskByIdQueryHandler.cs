using TaskManager.Domain.Common;
using TaskManager.Domain.Interfaces;
using TaskManager.Domain.Interfaces.Messaging;

namespace TaskManager.Application.Features.Tasks.GetTaskById;

public sealed class GetTaskByIdQueryHandler : IQueryHandler<GetTaskByIdQuery, Result<TaskDto>>
{
    private readonly ITaskRepository _taskRepository;

    public GetTaskByIdQueryHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<Result<TaskDto>> HandleAsync(GetTaskByIdQuery query, CancellationToken cancellationToken = default)
    {
        var task = await _taskRepository.GetByIdAsync(query.Id, query.UserId, cancellationToken);

        return task is null
            ? Result<TaskDto>.Failure("Tarea no encontrada.")
            : Result<TaskDto>.Success(TaskDto.FromEntity(task));
    }
}
