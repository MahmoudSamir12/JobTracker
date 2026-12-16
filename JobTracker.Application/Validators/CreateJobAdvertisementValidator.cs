using FluentValidation;
using JobTracker.Application.DTOs.JobAdvertisement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Application.Validators
{
    public class CreateJobAdvertisementValidator : AbstractValidator<CreateJobAdvertisementDto>
    {
        public CreateJobAdvertisementValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Job title is required.")
                .MaximumLength(200).WithMessage("Job title cannot exceed 200 characters.");

            RuleFor(x => x.CompanyId)
                .GreaterThan(0).WithMessage("A valid company must be selected.");

            RuleFor(x => x.CityId)
                .GreaterThan(0).WithMessage("A valid city must be selected.");

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Invalid application status.");

            RuleFor(x => x.PostedDate)
                .LessThanOrEqualTo(DateTime.UtcNow)
                .WithMessage("Posted date cannot be in the future.")
                .When(x => x.PostedDate.HasValue);

            RuleForEach(x => x.Sources).ChildRules(source =>
            {
                source.RuleFor(s => s.JobSourceId)
                    .GreaterThan(0).WithMessage("A valid job source must be selected.");

                source.RuleFor(s => s.Url)
                    .NotEmpty().WithMessage("Source URL is required.")
                    .Must(BeAValidUrl).WithMessage("Source URL must be a valid URL.");
            });
        }

        private static bool BeAValidUrl(string url) =>
            Uri.TryCreate(url, UriKind.Absolute, out var result) &&
            (result.Scheme == Uri.UriSchemeHttp || result.Scheme == Uri.UriSchemeHttps);
    }
}
