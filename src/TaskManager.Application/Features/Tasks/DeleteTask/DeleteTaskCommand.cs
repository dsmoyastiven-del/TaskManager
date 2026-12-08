using TaskManager.Domain.Common;
using TaskManager.Domain.Interfaces.Messaging;

namespace TaskManager.Application.Features.Tasks.DeleteTask;

public sealed record DeleteTaskCommand(Guid Id, Guid UserId) : ICommand<Result<bool>>;
