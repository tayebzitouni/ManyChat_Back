using ManyChat_back.Application.DTOS.RateDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Commands.RateCommands
{
    public class CreateRateCommand : IRequest<ResponseDto<string>>
    {
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Comment { get; set; }
        public int Stars { get; set; }
    }
}
