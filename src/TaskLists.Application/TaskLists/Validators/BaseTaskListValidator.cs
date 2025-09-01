using FluentValidation;

namespace TaskLists.Application.TaskLists;

public class BaseTaskListValidator<T> : AbstractValidator<T>
    where T : ITaskListValidator
{
    public BaseTaskListValidator()
    {
        CascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name is required.")
            .MinimumLength(1).WithMessage("Name must be at least 1 character.")
            .MaximumLength(255).WithMessage("Name must be at most 255 characters.")
            .Must(n => !string.IsNullOrWhiteSpace(n?.Trim()))
            .WithMessage("Name must not be whitespace.");
    }
}
