using MediatR;
using TaskTrackingSystem.Application.Features.TaskComments.DTOs;

namespace TaskTrackingSystem.Application.Features.TaskComments.Queries.GetTaskComments;

public record GetTaskCommentsQuery(Guid SprintTaskId) : IRequest<IReadOnlyList<CommentDto>>;
