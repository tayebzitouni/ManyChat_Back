using FluentValidation;
using ManyChat_back.Application.Commands.KeywordReplyCommands;
using ManyChat_back.Application.DTOS.KeywordReplyDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Validations.KeywordReplyValidators
{
    public class CreateKeywordReplyCommandValidator : AbstractValidator<CreateKeywordReplyCommand>
    {
        public CreateKeywordReplyCommandValidator()
        {
            RuleFor(x => x.Keyword)
                .NotEmpty().WithMessage("Keyword is required")
                .MaximumLength(50).WithMessage("Keyword too long");

            RuleFor(x => x.Reply)
                .NotEmpty().WithMessage("Reply text is required");

            
        }
    }
}
