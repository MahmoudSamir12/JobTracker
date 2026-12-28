using FluentValidation;
using JobTracker.Application.DTOs;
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

            RuleFor(x => x.Email)
                .EmailAddress().WithMessage("Enter a valid email address.")
                .MaximumLength(254).WithMessage("Email cannot exceed 254 characters.")
                .When(x => !string.IsNullOrWhiteSpace(x.Email));

            RuleFor(x => x.Phone)
                .Matches(@"^[+0-9 ()\-.]{5,30}$").WithMessage("Phone can have digits, spaces, + ( ) - and . only (5 to 30 characters).")
                .When(x => !string.IsNullOrWhiteSpace(x.Phone));

            RuleFor(x => x.CityId)
                .GreaterThan(0).WithMessage("A valid city must be selected.");
        }

        private static bool BeAValidUrl(string? url) =>
            Uri.TryCreate(url, UriKind.Absolute, out var result) &&
            (result.Scheme == Uri.UriSchemeHttp || result.Scheme == Uri.UriSchemeHttps);
    }
}