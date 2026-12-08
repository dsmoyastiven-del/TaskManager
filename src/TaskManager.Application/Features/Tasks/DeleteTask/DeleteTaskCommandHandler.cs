using TaskManager.Domain.Common;
using TaskManager.Domain.Interfaces;
using TaskManager.Domain.Interfaces.Messaging;

namespace TaskManager.Application.Features.Tasks.DeleteTask;

public sealed class DeleteTaskCommandHandler : ICommandHandler<DeleteTaskCommand, Result<bool>>
{
    private readonly ITaskRepository _taskRepository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteTaskCommandHandler(ITaskRepository taskRepository, IUnitOfWork unitOfWork)
    {
        _taskRepository = taskRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result<bool>> HandleAsync(DeleteTaskCommand command, CancellationToken cancellationToken = default)
    {
        var task = await _taskRepository.GetByIdAsync(command.Id, command.UserId, cancellationToken);
        if (task is null)
            return Result<bool>.Failure("Tarea no encontrada.");

        _taskRepository.Remove(task);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<bool>.Success(true);
    }
}
