using FluentValidation;
using ManyChat_back.Application.Commands.ContactUsCommands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Validations.ContactUsValidator
{
    public class CreateContactUsCommandValidator : AbstractValidator<CreateContactUsCommand>
    {
        public CreateContactUsCommandValidator()
        {
            RuleFor(x => x.FullName).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Subject).NotEmpty().MaximumLength(150);
            RuleFor(x => x.Message).NotEmpty().MaximumLength(1000);
        }
    }
}
