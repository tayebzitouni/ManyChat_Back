using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;

namespace ManyChat_back.Application.Commands.MessageCommands
{
    public class DeleteMessageCommand : IRequest<ResponseDto>
    {
        public int Id { get; set; }
    }
}
