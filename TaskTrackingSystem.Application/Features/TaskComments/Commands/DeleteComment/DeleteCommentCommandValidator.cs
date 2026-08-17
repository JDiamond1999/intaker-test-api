using FluentValidation;

namespace TaskTrackingSystem.Application.Features.TaskComments.Commands.DeleteComment;

public class DeleteCommentCommandValidator : AbstractValidator<DeleteCommentCommand>
{
    public DeleteCommentCommandValidator()
    {
        RuleFor(x => x.SprintTaskId)
            .NotEmpty();

        RuleFor(x => x.CommentId)
            .NotEmpty();
    }
}
