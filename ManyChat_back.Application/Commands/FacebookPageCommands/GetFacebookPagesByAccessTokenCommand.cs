using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ManyChat_back.Application.DTOS.FacebookPageDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;

namespace ManyChat_back.Application.Commands.FacebookPageCommands
{
    public class GetFacebookPagesByAccessTokenCommand
        : IRequest<ResponseDto<ICollection<FacebookPageGetDto>>>
    {
        public string UserId { get; set; }=null!;
    }
}
