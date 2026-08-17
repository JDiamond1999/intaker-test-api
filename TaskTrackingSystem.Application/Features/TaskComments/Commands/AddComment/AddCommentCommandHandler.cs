using MediatR;
using TaskTrackingSystem.Application.Common.Exceptions;
using TaskTrackingSystem.Application.Common.Interfaces;
using TaskTrackingSystem.Application.Features.TaskComments.DTOs;
using TaskTrackingSystem.Domain.Entities;
using TaskTrackingSystem.Domain.Repositories;

namespace TaskTrackingSystem.Application.Features.TaskComments.Commands.AddComment;

public class AddCommentCommandHandler : IRequestHandler<AddCommentCommand, CommentDto>
{
    private readonly ITaskCommentRepository _commentRepository;
    private readonly ISprintTaskRepository _taskRepository;
    private readonly ISprintRepository _sprintRepository;
    private readonly IUserRepository _userRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;

    public AddCommentCommandHandler(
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

    public async Task<CommentDto> Handle(AddCommentCommand request, CancellationToken cancellationToken)
    {
        var task = await _taskRepository.GetByIdAsync(request.SprintTaskId, cancellationToken)
            ?? throw new NotFoundException(nameof(SprintTask), request.SprintTaskId);

        await CommentAuthorization.EnsureTeamAccessAsync(
            task, _sprintRepository, _currentUserService, cancellationToken);

        var authorId = _currentUserService.UserId;

        var comment = new TaskComment
        {
            Id = Guid.NewGuid(),
            Body = request.Body,
            SprintTaskId = request.SprintTaskId,
            AuthorId = authorId
        };

        await _commentRepository.AddAsync(comment, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var author = await _userRepository.GetByIdAsync(authorId, cancellationToken);

        return new CommentDto(
            comment.Id,
            comment.Body,
            comment.AuthorId,
            author is not null ? $"{author.FirstName} {author.LastName}" : null,
            comment.CreatedAtUtc,
            comment.UpdatedAtUtc);
    }
}
