using TaskManager.Domain.Interfaces;
using TaskManager.Domain.Interfaces.Messaging;

namespace TaskManager.Application.Features.Tasks.GetTasks;

public sealed class GetTasksQueryHandler : IQueryHandler<GetTasksQuery, IReadOnlyList<TaskDto>>
{
    private readonly ITaskRepository _taskRepository;

    public GetTasksQueryHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<IReadOnlyList<TaskDto>> HandleAsync(GetTasksQuery query, CancellationToken cancellationToken = default)
    {
        var tasks = await _taskRepository.GetByUserIdAsync(query.UserId, cancellationToken);
        return tasks.Select(TaskDto.FromEntity).ToList();
    }
}
