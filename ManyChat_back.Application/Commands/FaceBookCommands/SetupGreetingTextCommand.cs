
using ManyChat_back.Application.DTOS.FacebookDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;

namespace ManyChat_back.Application.Commands.FaceBookCommands
{
    public class SetupGreetingTextCommand : IRequest<ResponseDto<SetupGreetingTextDto>>
    {
        public string Locale { get; set; } = null!;
        public string Text { get; set; } = null!;
        public string PageId { get; set; } = null!;
    }
}
