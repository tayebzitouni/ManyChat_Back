using ManyChat_back.Application.DTOS.FacebookDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;

namespace ManyChat_back.Application.Commands.FaceBookCommands
{
    public class SetupPersistentMenuCommand : IRequest<ResponseDto<SetupPersistentMenuDto>>
    {
        public string PageId { get; set; } = null!;

        public SetupPersistentMenuDto PersistentMenu { get; set; } = new();

    }
}
