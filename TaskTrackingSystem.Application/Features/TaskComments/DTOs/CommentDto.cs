namespace TaskTrackingSystem.Application.Features.TaskComments.DTOs;

public record CommentDto(
    Guid Id,
    string Body,
    Guid AuthorId,
    string? AuthorName,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);
