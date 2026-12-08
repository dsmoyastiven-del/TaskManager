using TaskManager.Domain.Common;
using TaskManager.Domain.Interfaces;
using TaskManager.Domain.Interfaces.Messaging;

namespace TaskManager.Application.Features.Tasks.UpdateTask;

public sealed class UpdateTaskCommandHandler : ICommandHandler<UpdateTaskCommand, Result<TaskDto>>
{
    private readonly ITaskRepository _taskRepository;
    private readonly IUnitOfWork _unitOfWork;

    public UpdateTaskCommandHandler(ITaskRepository taskRepository, IUnitOfWork unitOfWork)
    {
        _taskRepository = taskRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<TaskDto>> HandleAsync(UpdateTaskCommand command, CancellationToken cancellationToken = default)
    {
        var task = await _taskRepository.GetByIdAsync(command.Id, command.UserId, cancellationToken);
        if (task is null)
            return Result<TaskDto>.Failure("Tarea no encontrada.");

        var result = task.Update(command.Title, command.Description, command.DueDate, command.Status);
        if (result.IsFailure)
            return Result<TaskDto>.Failure(result.Error!);

        await _taskRepository.UpdateAsync(task);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<TaskDto>.Success(TaskDto.FromEntity(task));
    }
}
