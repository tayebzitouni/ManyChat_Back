using FluentValidation;
using ManyChat_back.Application.Commands.FacebookPageCommands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Validations.FacebookPageValidators
{
    public class DeleteFacebookPageCommandValidator : AbstractValidator<DeleteFacebookPageCommand>
    {
        public DeleteFacebookPageCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Id must be provided");
        }
    }
}
