using FluentValidation;
using RequestExecutionService.Models;

namespace RequestExecutionService.Validators
{
    public class ExecutionRequestValidator : AbstractValidator<ExecutionRequest>
    {
        public ExecutionRequestValidator()
        {
            RuleFor(x => x.ExecutorType)
                .IsInEnum()
                .WithErrorCode("ERR_UNSUPPORTED_EXECUTOR")
                .WithMessage("Unsupported executor type.");

            RuleFor(x => x.Method)
                .NotEmpty()
                .WithErrorCode("ERR_MISSING_METHOD")
                .WithMessage("HTTP method is required.");

            RuleFor(x => x.Path)
                .NotEmpty()
                .WithErrorCode("ERR_MISSING_PATH")
                .WithMessage("Path is required.");
        }
    }
}
