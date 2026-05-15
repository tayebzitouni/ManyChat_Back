using FluentValidation;
using ManyChat_back.Application.DTOS.UsersDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Validations.UserValidators
{
    public class CreateMainClientValidator : AbstractValidator<MainClientCreateDto>
    {
        public CreateMainClientValidator()
        {
            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("UserId is required");

            RuleFor(x => x.FacebookAccessToken)
                .NotEmpty().WithMessage("Facebook access token is required");
        }
    }
}
