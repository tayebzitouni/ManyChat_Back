using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using MediatR;
using ManyChat_back.Application.DTOS.SharedDtos;

namespace ManyChat_back.Application.Commands.AuthCommands
{
    public class ResendConfirmEmailCommand : IRequest<ResponseDto<bool>>
    {
        public string Email { get; set; }
    }
}
