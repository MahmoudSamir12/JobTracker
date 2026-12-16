using FluentValidation;
using JobTracker.Application.DTOs.JobNote;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Application.Validators
{
    public class CreateJobNoteValidator : AbstractValidator<CreateJobNoteDto>
    {
        public CreateJobNoteValidator()
        {
            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Note content is required.")
                .MaximumLength(2000).WithMessage("Note cannot exceed 2000 characters.");

            RuleFor(x => x.JobAdvertisementId)
                .GreaterThan(0).WithMessage("Invalid job advertisement id.");
        }
    }
}
