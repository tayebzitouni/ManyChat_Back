using FluentValidation;
using ManyChat_back.Application.Commands.UserCommands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Validations.UserValidators
{
    public class ConfirmEmailStatusCommandValidator : AbstractValidator<ConfirmEmailStatusCommand>
    {
        public ConfirmEmailStatusCommandValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId is required");
        }
    }
}
