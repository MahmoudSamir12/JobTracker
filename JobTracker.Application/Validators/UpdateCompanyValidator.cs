using FluentValidation;
using JobTracker.Application.DTOs.Company;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Application.Validators
{
    public class UpdateCompanyValidator : AbstractValidator<UpdateCompanyDto>
    {
        public UpdateCompanyValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Invalid company id.");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Company name is required.")
                .MaximumLength(150).WithMessage("Company name cannot exceed 150 characters.");

            RuleFor(x => x.Website)
                .Must(BeAValidUrl).WithMessage("Website must be a valid URL starting with http or https.")
                .When(x => !string.IsNullOrEmpty(x.Website));

            RuleFor(x => x.CityId)
                .GreaterThan(0).WithMessage("A valid city must be selected.");
        }

        private static bool BeAValidUrl(string? url) =>
            Uri.TryCreate(url, UriKind.Absolute, out var result) &&
            (result.Scheme == Uri.UriSchemeHttp || result.Scheme == Uri.UriSchemeHttps);
    }
}
