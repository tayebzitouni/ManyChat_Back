using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;

namespace ManyChat_back.Application.Commands.FacebookPageCommands
{
    public class SubscribeFacebookPageToUserInAppPotCommand : IRequest<ResponseDto<bool>>
    {
        public string UserId { get; set; }
        public string PageId { get; set; }
    }
}
