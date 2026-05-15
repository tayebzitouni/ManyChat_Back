using FluentValidation;
using ManyChat_back.Application.Commands.FacebookPageCommands;
using ManyChat_back.Application.DTOS.FacebookPageDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Validations.FacebookPageValidators
{
    public class UpdateFacebookPageCommandValidator : AbstractValidator<UpdateFacebookPageCommand>
    {
        public UpdateFacebookPageCommandValidator()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Id must be provided");

            RuleFor(x => x.PageName)
                .NotEmpty().WithMessage("PageName is required")
                .MaximumLength(100).WithMessage("PageName is too long");

            RuleFor(x => x.AccessToken)
                .NotEmpty().WithMessage("AccessToken is required");
        }
    }
}
