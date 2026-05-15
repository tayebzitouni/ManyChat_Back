using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Application.DTOS.UsersDtos;
using MediatR;

namespace ManyChat_back.Application.Commands.AuthCommands
{
    public class CreateUserCommand : BasicDataUserDto, IRequest<ResponseDto>
    {
        public string Password { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
