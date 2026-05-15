using ManyChat_back.Application.DTOS.DiscountDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Commands.DiscountCommands
{
    public class CreateDiscountCommand : IRequest<ResponseDto<string>>
    {
        public DiscountCreateDto Discount { get; set; } = null!;
    }
}
