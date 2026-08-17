using MediatR;
using TaskTrackingSystem.Application.Common.Exceptions;
using TaskTrackingSystem.Application.Common.Interfaces;
using TaskTrackingSystem.Application.Features.TaskComments.DTOs;
using TaskTrackingSystem.Domain.Entities;
using TaskTrackingSystem.Domain.Repositories;

namespace TaskTrackingSystem.Application.Features.TaskComments.Commands.UpdateComment;

public class UpdateCommentCommandHandler : IRequestHandler<UpdateCommentCommand, CommentDto>
{
    private readonly ITaskCommentRepository _commentRepository;
    private readonly ISprintTaskRepository _taskRepository;
    private readonly ISprintRepository _sprintRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public UpdateCommentCommandHandler(
        ITaskCommentRepository commentRepository,
        ISprintTaskRepository taskRepository,
        ISprintRepository sprintRepository,
        IUserRepository userRepository,
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService)
    {
        _commentRepository = commentRepository;
        _taskRepository = taskRepository;
        _sprintRepository = sprintRepository;
        _userRepository = userRepository;
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
    }

    public async Task<CommentDto> Handle(UpdateCommentCommand request, CancellationToken cancellationToken)
    {
        var comment = await _commentRepository.GetByIdAsync(request.CommentId, cancellationToken);
        if (comment is null || comment.SprintTaskId != request.SprintTaskId)
            throw new NotFoundException(nameof(TaskComment), request.CommentId);

        var task = await _taskRepository.GetByIdAsync(comment.SprintTaskId, cancellationToken)
            ?? throw new NotFoundException(nameof(SprintTask), comment.SprintTaskId);

        await CommentAuthorization.EnsureTeamAccessAsync(
            task, _sprintRepository, _currentUserService, cancellationToken);
        CommentAuthorization.EnsureCanModify(comment, _currentUserService);

        comment.Body = request.Body;

        _commentRepository.Update(comment);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var author = await _userRepository.GetByIdAsync(comment.AuthorId, cancellationToken);

        return new CommentDto(
            comment.Id,
            comment.Body,
            comment.AuthorId,
            author is not null ? $"{author.FirstName} {author.LastName}" : null,
            comment.CreatedAtUtc,
            comment.UpdatedAtUtc);
    }
}
