using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;

namespace ManyChat_back.Application.Commands.AuthCommands
{
    public class LoginCommand : IRequest<AuthModel>
    {
        public string Email { get; set; }
        public string Password { get; set; }
    }
}
