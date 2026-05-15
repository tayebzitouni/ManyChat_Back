using ManyChat_back.Application.DTOS.SubscriberDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;

namespace ManyChat_back.Application.Commands.SubscriberCommands
{
    public class CreateSubscriberCommand : IRequest<ResponseDto<SubscriberGetDto>>
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public int FacebookPageId { get; set; }
        public bool IsActive { get; set; }
        public string ProfilePicUrl { get; set; }

    }
}
