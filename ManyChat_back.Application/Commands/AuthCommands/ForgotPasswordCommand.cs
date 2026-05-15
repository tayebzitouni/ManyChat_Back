using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;

namespace ManyChat_back.Application.Commands.AuthCommands
{
    public class ForgotPasswordCommand : IRequest<ResponseDto>
    {
        public string Email { get; set; }
    }
}
