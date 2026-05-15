using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;

namespace ManyChat_back.Application.Commands.FacebookPageCommands
{
    public class DeleteFacebookPageCommand : IRequest<ResponseDto>
    {
        public int Id { get; set; }
    }
}
