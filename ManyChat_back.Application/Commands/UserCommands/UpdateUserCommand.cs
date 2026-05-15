using ManyChat_back.Application.DTOS.UsersDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;

namespace ManyChat_back.Application.Commands.UserCommands
{
    public class UpdateUserCommand : IRequest<ResponseDto<UserDto>>
    {
        public string UserId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
    }
}
