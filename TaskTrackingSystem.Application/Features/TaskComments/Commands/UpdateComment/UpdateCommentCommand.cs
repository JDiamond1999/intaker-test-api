using MediatR;
using TaskTrackingSystem.Application.Features.TaskComments.DTOs;

namespace TaskTrackingSystem.Application.Features.TaskComments.Commands.UpdateComment;

public record UpdateCommentCommand(Guid SprintTaskId, Guid CommentId, string Body) : IRequest<CommentDto>;
