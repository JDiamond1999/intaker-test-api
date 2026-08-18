using NSubstitute;
using TaskTrackingSystem.Application.Common.Authorization;
using TaskTrackingSystem.Application.Common.Exceptions;
using TaskTrackingSystem.Application.Common.Interfaces;
using TaskTrackingSystem.Domain.Entities;
using TaskTrackingSystem.Domain.Repositories;
using Xunit;

namespace TaskTrackingSystem.Application.Tests.Common.Authorization;

public class TeamAccessGuardTests
{
    private readonly ISprintTaskRepository _taskRepository = Substitute.For<ISprintTaskRepository>();
    private readonly ISprintRepository _sprintRepository = Substitute.For<ISprintRepository>();
    private readonly ICurrentUserService _currentUser = Substitute.For<ICurrentUserService>();

    private static readonly Guid MyTeam = Guid.NewGuid();
    private static readonly Guid OtherTeam = Guid.NewGuid();

    private TeamAccessGuard CreateGuard() => new(_taskRepository, _sprintRepository, _currentUser);

    private void AsMemberOf(Guid teamId)
    {
        _currentUser.IsAdmin.Returns(false);
        _currentUser.GetTeamIdAsync(Arg.Any<CancellationToken>()).Returns((Guid?)teamId);
    }

    private void AsTeamlessMember()
    {
        _currentUser.IsAdmin.Returns(false);
        _currentUser.GetTeamIdAsync(Arg.Any<CancellationToken>()).Returns((Guid?)null);
    }

    private void AsAdmin() => _currentUser.IsAdmin.Returns(true);

    // ---- EnsureTeamAccessAsync ----

    [Fact]
    public async Task Team_MemberOfSameTeam_DoesNotThrow()
    {
        AsMemberOf(MyTeam);
        await CreateGuard().EnsureTeamAccessAsync(MyTeam);
    }

    [Fact]
    public async Task Team_MemberOfOtherTeam_Throws403()
    {
        AsMemberOf(MyTeam);
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => CreateGuard().EnsureTeamAccessAsync(OtherTeam));
    }

    [Fact]
    public async Task Team_TeamlessMember_Throws403()
    {
        AsTeamlessMember();
        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => CreateGuard().EnsureTeamAccessAsync(MyTeam));
    }

    [Fact]
    public async Task Team_Admin_DoesNotThrow()
    {
        AsAdmin();
        await CreateGuard().EnsureTeamAccessAsync(OtherTeam);
    }

    // ---- EnsureSprintAccessAsync ----

    [Fact]
    public async Task Sprint_InSameTeam_DoesNotThrow()
    {
        var sprintId = Guid.NewGuid();
        AsMemberOf(MyTeam);
        _sprintRepository.GetByIdAsync(sprintId, Arg.Any<CancellationToken>())
            .Returns(new Sprint { Id = sprintId, TeamId = MyTeam });

        await CreateGuard().EnsureSprintAccessAsync(sprintId);
    }

    [Fact]
    public async Task Sprint_InOtherTeam_Throws403()
    {
        var sprintId = Guid.NewGuid();
        AsMemberOf(MyTeam);
        _sprintRepository.GetByIdAsync(sprintId, Arg.Any<CancellationToken>())
            .Returns(new Sprint { Id = sprintId, TeamId = OtherTeam });

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => CreateGuard().EnsureSprintAccessAsync(sprintId));
    }

    [Fact]
    public async Task Sprint_Missing_ThrowsNotFound()
    {
        var sprintId = Guid.NewGuid();
        AsMemberOf(MyTeam);
        _sprintRepository.GetByIdAsync(sprintId, Arg.Any<CancellationToken>())
            .Returns((Sprint?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => CreateGuard().EnsureSprintAccessAsync(sprintId));
    }

    // ---- EnsureTaskAccessAsync (team resolved via task -> sprint) ----

    [Fact]
    public async Task Task_InSameTeam_DoesNotThrow()
    {
        var taskId = Guid.NewGuid();
        var sprintId = Guid.NewGuid();
        AsMemberOf(MyTeam);
        _taskRepository.GetByIdAsync(taskId, Arg.Any<CancellationToken>())
            .Returns(new SprintTask { Id = taskId, SprintId = sprintId });
        _sprintRepository.GetByIdAsync(sprintId, Arg.Any<CancellationToken>())
            .Returns(new Sprint { Id = sprintId, TeamId = MyTeam });

        await CreateGuard().EnsureTaskAccessAsync(taskId);
    }

    [Fact]
    public async Task Task_InOtherTeam_Throws403()
    {
        var taskId = Guid.NewGuid();
        var sprintId = Guid.NewGuid();
        AsMemberOf(MyTeam);
        _taskRepository.GetByIdAsync(taskId, Arg.Any<CancellationToken>())
            .Returns(new SprintTask { Id = taskId, SprintId = sprintId });
        _sprintRepository.GetByIdAsync(sprintId, Arg.Any<CancellationToken>())
            .Returns(new Sprint { Id = sprintId, TeamId = OtherTeam });

        await Assert.ThrowsAsync<UnauthorizedAccessException>(
            () => CreateGuard().EnsureTaskAccessAsync(taskId));
    }

    [Fact]
    public async Task Task_Missing_ThrowsNotFound()
    {
        var taskId = Guid.NewGuid();
        AsMemberOf(MyTeam);
        _taskRepository.GetByIdAsync(taskId, Arg.Any<CancellationToken>())
            .Returns((SprintTask?)null);

        await Assert.ThrowsAsync<NotFoundException>(
            () => CreateGuard().EnsureTaskAccessAsync(taskId));
    }

    [Fact]
    public async Task Task_Admin_DoesNotThrow_WithoutAnyLookups()
    {
        AsAdmin();
        await CreateGuard().EnsureTaskAccessAsync(Guid.NewGuid());

        await _taskRepository.DidNotReceiveWithAnyArgs().GetByIdAsync(default, default);
        await _sprintRepository.DidNotReceiveWithAnyArgs().GetByIdAsync(default, default);
    }
}
