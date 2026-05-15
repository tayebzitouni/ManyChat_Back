using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Commands.RateCommands
{
    public class UpdateRateCommand : IRequest<ResponseDto<string>>
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public string Comment { get; set; }
        public int Stars { get; set; }
        public bool IsActive { get; set; }
    }
}
