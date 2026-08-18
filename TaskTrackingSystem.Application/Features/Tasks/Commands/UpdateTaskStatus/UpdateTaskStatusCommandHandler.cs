using MediatR;
using TaskTrackingSystem.Application.Common.Authorization;
using TaskTrackingSystem.Application.Common.Exceptions;
using TaskTrackingSystem.Domain.Repositories;

namespace TaskTrackingSystem.Application.Features.Tasks.Commands.UpdateTaskStatus;

public class UpdateTaskStatusCommandHandler : IRequestHandler<UpdateTaskStatusCommand, Unit>
{
    private readonly ISprintTaskRepository _taskRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITeamAccessGuard _teamAccessGuard;

    public UpdateTaskStatusCommandHandler(ISprintTaskRepository taskRepository, IUnitOfWork unitOfWork, ITeamAccessGuard teamAccessGuard)
    {
        _taskRepository = taskRepository;
        _unitOfWork = unitOfWork;
        _teamAccessGuard = teamAccessGuard;
    }

    public async Task<Unit> Handle(UpdateTaskStatusCommand request, CancellationToken cancellationToken)
    {
        await _teamAccessGuard.EnsureTaskAccessAsync(request.Id, cancellationToken);

        var task = await _taskRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.SprintTask), request.Id);

        task.Status = request.Status;

        _taskRepository.Update(task);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
