using ManyChat_back.Application.DTOS.FacebookDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;

namespace ManyChat_back.Application.Commands.FaceBookCommands
{
    public class FacebookWebhookCommand : IRequest<ResponseDto<bool>>
    {
        public FacebookWebhookDto WebhookData { get; set; } = null!;
    }
}
