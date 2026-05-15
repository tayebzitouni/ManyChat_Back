using FluentValidation;
using ManyChat_back.Application.Commands.RateCommands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Validations.RateValidator
{
    public class UpdateRateCommandValidator : AbstractValidator<UpdateRateCommand>
    {
        public UpdateRateCommandValidator()
        {
            RuleFor(x => x.Id).GreaterThan(0);
            RuleFor(x => x.UserName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Comment).NotEmpty().MaximumLength(1000);
            RuleFor(x => x.Stars).InclusiveBetween(1, 5);
        }
    }
}
