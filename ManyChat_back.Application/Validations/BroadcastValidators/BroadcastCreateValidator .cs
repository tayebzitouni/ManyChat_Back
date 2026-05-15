using FluentValidation;
using ManyChat_back.Application.DTOS.BroadcastDtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Validations.BroadcastValidators
{
    public class BroadcastCreateValidator : AbstractValidator<BroadcastCreateDto>
    {
        public BroadcastCreateValidator()
        {
            RuleFor(x => x.Title).NotEmpty().MaximumLength(200);
            RuleFor(x => x.MessageContent).NotEmpty();
            RuleFor(x => x.ScheduledAt)
                .GreaterThanOrEqualTo(DateTime.UtcNow)
                .WithMessage("يجب أن يكون التاريخ في المستقبل.");
            RuleFor(x => x.PageId).GreaterThan(0);
        }
    }
}
