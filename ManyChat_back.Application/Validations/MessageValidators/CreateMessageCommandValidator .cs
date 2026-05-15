using FluentValidation;
using ManyChat_back.Application.Commands.MessageCommands;
using ManyChat_back.Application.DTOS.MessageDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Validations.MessageValidators
{
    public class CreateMessageCommandValidator : AbstractValidator<CreateMessageCommand>
    {
        public CreateMessageCommandValidator()
        {
            RuleFor(x => x.Content)
                .NotEmpty().WithMessage("Content is required")
                .MaximumLength(500).WithMessage("Content too long");

            RuleFor(x => x.FacebookPageId)
                .GreaterThan(0).WithMessage("FacebookPageId must be provided");

            RuleFor(x => x.SubscriberId)
                .GreaterThan(0).WithMessage("SubscriberId must be provided");
        }
    }
}
