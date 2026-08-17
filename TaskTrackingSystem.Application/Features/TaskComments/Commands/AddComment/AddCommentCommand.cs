using MediatR;
using TaskTrackingSystem.Application.Features.TaskComments.DTOs;

namespace TaskTrackingSystem.Application.Features.TaskComments.Commands.AddComment;

public record AddCommentCommand(Guid SprintTaskId, string Body) : IRequest<CommentDto>;
