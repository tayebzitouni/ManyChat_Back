using ManyChat_back.Application.DTOS.MessageDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;

namespace ManyChat_back.Application.Commands.MessageCommands
{
    public class CreateMessageCommand : IRequest<ResponseDto<MessageGetDto>>
    {
        public string Content { get; set; }
        public int FacebookPageId { get; set; }
        public int SubscriberId { get; set; }
        public string ReceiverId { get; set; } = null!;
    }
}
