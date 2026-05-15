using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Commands.DiscountCommands
{
    public class DeleteDiscountCommand : IRequest<ResponseDto<string>>
    {
        public int Id { get; set; }

        public DeleteDiscountCommand(int id)
        {
            Id = id;
        }
    }
}
