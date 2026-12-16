using FluentValidation;
using JobTracker.Application.DTOs.JobSource;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Application.Validators
{
    public class CreateJobSourceValidator : AbstractValidator<CreateJobSourceDto>
    {
        public CreateJobSourceValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Source name is required.")
                .MaximumLength(100).WithMessage("Source name cannot exceed 100 characters.");

            RuleFor(x => x.BaseUrl)
                .Must(BeAValidUrl).WithMessage("Base URL must be a valid URL starting with http or https.")
                .When(x => !string.IsNullOrEmpty(x.BaseUrl));
        }

        private static bool BeAValidUrl(string? url) =>
            Uri.TryCreate(url, UriKind.Absolute, out var result) &&
            (result.Scheme == Uri.UriSchemeHttp || result.Scheme == Uri.UriSchemeHttps);
    }
}
