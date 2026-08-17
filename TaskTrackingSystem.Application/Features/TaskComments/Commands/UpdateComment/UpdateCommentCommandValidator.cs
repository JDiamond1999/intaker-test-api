using FluentValidation;

namespace TaskTrackingSystem.Application.Features.TaskComments.Commands.UpdateComment;

public class UpdateCommentCommandValidator : AbstractValidator<UpdateCommentCommand>
{
    public UpdateCommentCommandValidator()
    {
        RuleFor(x => x.SprintTaskId)
            .NotEmpty();

        RuleFor(x => x.CommentId)
            .NotEmpty();

        RuleFor(x => x.Body)
            .NotEmpty()
            .MaximumLength(2000);
    }
}
