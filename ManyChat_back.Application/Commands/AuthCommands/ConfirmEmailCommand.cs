using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using ManyChat_back.Application.DTOS.SharedDtos;

namespace ManyChat_back.Application.Commands.AuthCommands
{
    public class ConfirmEmailCommand : IRequest<ResponseDto<bool>>
    {
        public string Email { get; set; }
        public string Token { get; set; }

        public ConfirmEmailCommand(string email, string token)
        {
            Email = email;
            Token = token;
        }
    }
}
