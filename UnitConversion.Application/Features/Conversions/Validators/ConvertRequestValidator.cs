using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FluentValidation;
using UnitConversion.Application.Features.Conversions.Dtos;

namespace UnitConversion.Application.Features.Conversions.Validators
{
    public class ConvertRequestValidator : AbstractValidator<ConvertRequest>
    {
        public ConvertRequestValidator()
        {
            RuleFor(x => x.From)
                .NotEmpty();

            RuleFor(x => x.To)
                .NotEmpty();

            RuleFor(x => x.From)
                .NotEqual(x => x.To)
                .WithMessage(
                    "Source and target units cannot be same.");
        }
    }
}
