using MediatR;

namespace TaskTrackingSystem.Application.Features.TaskComments.Commands.DeleteComment;

public record DeleteCommentCommand(Guid SprintTaskId, Guid CommentId) : IRequest<Unit>;
