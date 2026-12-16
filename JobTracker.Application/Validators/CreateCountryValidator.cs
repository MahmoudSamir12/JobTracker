using FluentValidation;
using JobTracker.Application.DTOs.Country;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTracker.Application.Validators
{
    public class CreateCountryValidator : AbstractValidator<CreateCountryDto>
    {
        public CreateCountryValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Country name is required.")
                .MaximumLength(100).WithMessage("Country name cannot exceed 100 characters.");

            RuleFor(x => x.Code)
                .NotEmpty().WithMessage("Country code is required.")
                .Length(2, 3).WithMessage("Country code must be 2 or 3 characters.")
                .Matches("^[A-Z]+$").WithMessage("Country code must be uppercase letters only.");

            RuleFor(x => x.FlagEmoji)
                .MaximumLength(10).When(x => x.FlagEmoji is not null);
        }
    }
}
