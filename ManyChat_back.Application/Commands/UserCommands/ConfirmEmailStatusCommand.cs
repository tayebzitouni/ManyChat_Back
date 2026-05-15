using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;

namespace ManyChat_back.Application.Commands.UserCommands
{
    public class ConfirmEmailStatusCommand : IRequest<ResponseDto>
    {
        public string UserId { get; set; }
    }
}
