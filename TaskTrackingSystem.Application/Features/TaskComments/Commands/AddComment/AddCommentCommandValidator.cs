using FluentValidation;

namespace TaskTrackingSystem.Application.Features.TaskComments.Commands.AddComment;

public class AddCommentCommandValidator : AbstractValidator<AddCommentCommand>
{
    public AddCommentCommandValidator()
    {
        RuleFor(x => x.SprintTaskId)
            .NotEmpty();

        RuleFor(x => x.Body)
            .NotEmpty()
            .MaximumLength(2000);
    }
}
