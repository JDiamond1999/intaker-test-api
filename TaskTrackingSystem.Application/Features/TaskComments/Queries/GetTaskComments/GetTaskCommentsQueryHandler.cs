using MediatR;
using TaskTrackingSystem.Application.Common.Exceptions;
using TaskTrackingSystem.Application.Common.Interfaces;
using TaskTrackingSystem.Application.Features.TaskComments.DTOs;
using TaskTrackingSystem.Domain.Entities;
using TaskTrackingSystem.Domain.Repositories;

namespace TaskTrackingSystem.Application.Features.TaskComments.Queries.GetTaskComments;

public class GetTaskCommentsQueryHandler : IRequestHandler<GetTaskCommentsQuery, IReadOnlyList<CommentDto>>
{
    private readonly ITaskCommentRepository _commentRepository;
    private readonly ISprintTaskRepository _taskRepository;
    private readonly ISprintRepository _sprintRepository;
    private readonly ICurrentUserService _currentUserService;

    public GetTaskCommentsQueryHandler(
        ITaskCommentRepository commentRepository,
        ISprintTaskRepository taskRepository,
        ISprintRepository sprintRepository,
        ICurrentUserService currentUserService)
    {
        _commentRepository = commentRepository;
        _taskRepository = taskRepository;
        _sprintRepository = sprintRepository;
        _currentUserService = currentUserService;
    }

    public async Task<IReadOnlyList<CommentDto>> Handle(GetTaskCommentsQuery request, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.SprintTaskId, cancellationToken)
            ?? throw new NotFoundException(nameof(SprintTask), request.SprintTaskId);

        await CommentAuthorization.EnsureTeamAccessAsync(
            task, _sprintRepository, _currentUserService, cancellationToken);

        var comments = await _commentRepository.GetByTaskIdAsync(request.SprintTaskId, cancellationToken);

        return comments
            .Select(c => new CommentDto(
                c.Id,
                c.Body,
                c.AuthorId,
                c.Author is not null ? $"{c.Author.FirstName} {c.Author.LastName}" : null,
                c.CreatedAtUtc,
                c.UpdatedAtUtc))
            .ToList()
            .AsReadOnly();
    }
}
