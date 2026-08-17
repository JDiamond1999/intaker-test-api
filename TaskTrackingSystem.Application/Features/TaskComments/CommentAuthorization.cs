using TaskTrackingSystem.Application.Common.Exceptions;
using TaskTrackingSystem.Application.Common.Interfaces;
using TaskTrackingSystem.Domain.Entities;
using TaskTrackingSystem.Domain.Repositories;

namespace TaskTrackingSystem.Application.Features.TaskComments;

/// <summary>
/// Shared team/ownership scoping for task comments. Mirrors the per-handler pattern in
/// <c>GetSprintsQueryHandler</c>: admins are unrestricted, otherwise access is limited to the
/// caller's own team. A comment's team is resolved through its task's sprint.
/// </summary>
internal static class CommentAuthorization
{
    /// <summary>Throws 403 unless the caller is an admin or belongs to the task's team.</summary>
    public static async Task EnsureTeamAccessAsync(
        SprintTask task,
        ISprintRepository sprintRepository,
        ICurrentUserService currentUserService,
        CancellationToken cancellationToken)
    {
        if (currentUserService.IsAdmin)
            return;

        var sprint = await sprintRepository.GetByIdAsync(task.SprintId, cancellationToken)
            ?? throw new NotFoundException(nameof(Sprint), task.SprintId);

        var teamId = await currentUserService.GetTeamIdAsync(cancellationToken)
            ?? throw new InvalidOperationException("User does not belong to a team.");

        if (sprint.TeamId != teamId)
            throw new UnauthorizedAccessException("You do not have access to this task.");
    }

    /// <summary>Throws 403 unless the caller authored the comment or is an admin.</summary>
    public static void EnsureCanModify(TaskComment comment, ICurrentUserService currentUserService)
    {
        if (currentUserService.IsAdmin)
            return;

        if (comment.AuthorId != currentUserService.UserId)
            throw new UnauthorizedAccessException("You can only modify your own comments.");
    }
}
