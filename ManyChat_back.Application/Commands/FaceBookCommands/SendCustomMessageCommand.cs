using ManyChat_back.Application.DTOS.FacebookDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;

namespace ManyChat_back.Application.Commands.FaceBookCommands
{
    public class SendCustomMessageCommand : IRequest<ResponseDto<bool>>
    {
        public SendCustomMessageDto SendCustomMessageDto { get; set; } = null!;
    }
}
