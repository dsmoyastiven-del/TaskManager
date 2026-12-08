using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;
using TaskManager.Domain.Interfaces.Messaging;
using TaskManager.Domain.Common;

namespace TaskManager.Application.Features.Tasks.CreateTask;
public sealed class CreateTaskCommandHandler : ICommandHandler<CreateTaskCommand, Result<TaskDto>>
{
    private readonly ITaskRepository _taskRepository;
    private readonly IUnitOfWork _unitOfWork;

    public CreateTaskCommandHandler(ITaskRepository taskRepository, IUnitOfWork unitOfWork)
    {
        _taskRepository = taskRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<TaskDto>> HandleAsync(CreateTaskCommand command, CancellationToken cancellationToken = default)
    {
        var result = TaskItem.Create(command.UserId, command.Title, command.Description, command.DueDate);
        if (result.IsFailure)
            return Result<TaskDto>.Failure(result.Error!);

        var task = result.Value!;
        await _taskRepository.AddAsync(task, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<TaskDto>.Success(TaskDto.FromEntity(task));
    }
}