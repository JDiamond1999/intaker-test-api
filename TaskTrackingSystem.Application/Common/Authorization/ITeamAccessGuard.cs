namespace TaskTrackingSystem.Application.Common.Authorization;

/// <summary>
/// Enforces team-scoped access on resources addressed by id. Admins are unrestricted;
/// everyone else may only act on resources belonging to their own team. Throws
/// <see cref="UnauthorizedAccessException"/> (→ 403) when access is denied.
/// </summary>
public interface ITeamAccessGuard
{
    /// <summary>Ensures the caller may act on the given task (team resolved via task → sprint).</summary>
    Task EnsureTaskAccessAsync(Guid taskId, CancellationToken cancellationToken = default);

    /// <summary>Ensures the caller may act on the given sprint (team resolved via sprint).</summary>
    Task EnsureSprintAccessAsync(Guid sprintId, CancellationToken cancellationToken = default);

    /// <summary>Ensures the caller belongs to the given team.</summary>
    Task EnsureTeamAccessAsync(Guid teamId, CancellationToken cancellationToken = default);
}
