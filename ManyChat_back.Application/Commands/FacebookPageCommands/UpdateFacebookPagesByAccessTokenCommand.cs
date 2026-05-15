using ManyChat_back.Application.DTOS.FacebookPageDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;

namespace ManyChat_back.Application.Commands.FacebookPageCommands
{
    public class UpdateFacebookPagesByAccessTokenCommand : IRequest<ResponseDto<ICollection<FacebookPageGetDto>>>
    {
        public string UserId { get; set; } = null!;
    }
}
