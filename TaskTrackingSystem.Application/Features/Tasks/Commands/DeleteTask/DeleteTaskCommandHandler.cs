using MediatR;
using TaskTrackingSystem.Application.Common.Authorization;
using TaskTrackingSystem.Application.Common;
using TaskTrackingSystem.Application.Common.Exceptions;
using TaskTrackingSystem.Application.Common.Interfaces;
using TaskTrackingSystem.Domain.Repositories;

namespace TaskTrackingSystem.Application.Features.Tasks.Commands.DeleteTask;

public class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand, Unit>
{
    private readonly ISprintTaskRepository _taskRepository;
    private readonly ISprintRepository _sprintRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICacheService _cacheService;
    private readonly ITeamAccessGuard _teamAccessGuard;

    public DeleteTaskCommandHandler(
        ISprintTaskRepository taskRepository,
        ISprintRepository sprintRepository,
        IUnitOfWork unitOfWork,
        ICacheService cacheService,
        ITeamAccessGuard teamAccessGuard)
    {
        _taskRepository = taskRepository;
        _sprintRepository = sprintRepository;
        _unitOfWork = unitOfWork;
        _cacheService = cacheService;
        _teamAccessGuard = teamAccessGuard;
    }

    public async Task<Unit> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        await _teamAccessGuard.EnsureTaskAccessAsync(request.Id, cancellationToken);

        var task = await _taskRepository.GetByIdAsync(request.Id, cancellationToken)
            ?? throw new NotFoundException(nameof(Domain.Entities.SprintTask), request.Id);

        var sprintId = task.SprintId;

        var sprint = await _sprintRepository.GetByIdAsync(sprintId, cancellationToken);

        _taskRepository.Remove(task);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (sprint is not null)
            await _cacheService.RemoveAsync(CacheKeys.SprintsByTeam(sprint.TeamId), cancellationToken);

        return Unit.Value;
    }
}
