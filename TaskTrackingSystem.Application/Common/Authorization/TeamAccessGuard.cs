using TaskTrackingSystem.Application.Common.Exceptions;
using TaskTrackingSystem.Application.Common.Interfaces;
using TaskTrackingSystem.Domain.Entities;
using TaskTrackingSystem.Domain.Repositories;

namespace TaskTrackingSystem.Application.Common.Authorization;

/// <summary>
/// Central team-scoped authorization. Mirrors the per-handler scoping pattern used by the
/// list queries (<c>GetSprintsQueryHandler</c> / <c>GetTeamsQueryHandler</c>) and applies it
/// to the by-id read/write handlers that would otherwise let any authenticated user act on
/// any resource by supplying its id.
/// </summary>
public class TeamAccessGuard : ITeamAccessGuard
{
    private readonly ISprintTaskRepository _taskRepository;
    private readonly ISprintRepository _sprintRepository;
    private readonly ICurrentUserService _currentUserService;

    public TeamAccessGuard(
        ISprintTaskRepository taskRepository,
        ISprintRepository sprintRepository,
        ICurrentUserService currentUserService)
    {
        _taskRepository = taskRepository;
        _sprintRepository = sprintRepository;
        _currentUserService = currentUserService;
    }

    public async Task EnsureTaskAccessAsync(Guid taskId, CancellationToken cancellationToken = default)
    {
        if (_currentUserService.IsAdmin)
            return;

        var task = await _taskRepository.GetByIdAsync(taskId, cancellationToken)
            ?? throw new NotFoundException(nameof(SprintTask), taskId);

        await EnsureSprintTeamAsync(task.SprintId, cancellationToken);
    }

    public async Task EnsureSprintAccessAsync(Guid sprintId, CancellationToken cancellationToken = default)
    {
        if (_currentUserService.IsAdmin)
            return;

        await EnsureSprintTeamAsync(sprintId, cancellationToken);
    }

    public async Task EnsureTeamAccessAsync(Guid teamId, CancellationToken cancellationToken = default)
    {
        if (_currentUserService.IsAdmin)
            return;

        await EnsureMemberOfAsync(teamId, cancellationToken);
    }

    private async Task EnsureSprintTeamAsync(Guid sprintId, CancellationToken cancellationToken)
    {
        var sprint = await _sprintRepository.GetByIdAsync(sprintId, cancellationToken)
            ?? throw new NotFoundException(nameof(Sprint), sprintId);

        await EnsureMemberOfAsync(sprint.TeamId, cancellationToken);
    }

    private async Task EnsureMemberOfAsync(Guid teamId, CancellationToken cancellationToken)
    {
        var userTeamId = await _currentUserService.GetTeamIdAsync(cancellationToken);
        if (userTeamId != teamId)
            throw new UnauthorizedAccessException("You do not have access to this resource.");
    }
}
