using ManyChat_back.Application.DTOS.FacebookPageDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;

namespace ManyChat_back.Application.Commands.FacebookPageCommands
{
    public class GetFacebookPageByIdCommand : IRequest<ResponseDto<FacebookPageGetDto>>
    {
        public int Id { get; set; }
    }
}
