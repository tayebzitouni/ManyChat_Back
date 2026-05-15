using ManyChat_back.Application.DTOS.FacebookDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;

namespace ManyChat_back.Application.Commands.FaceBookCommands
{
    public class SetupButtonCommand : IRequest<ResponseDto<ButtonPageDto>>
    {
        public int PageId { get; set; }
        public string? Title { get; set; }
    }
}
