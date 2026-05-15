using ManyChat_back.Application.DTOS.KeywordReplyDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;

namespace ManyChat_back.Application.Commands.KeywordReplyCommands
{
    public class CreateKeywordReplyCommand : IRequest<ResponseDto<KeywordReplyGetDto>>
    {
        public string Keyword { get; set; }
        public string Reply { get; set; }
        public bool IsActive { get; set; }
        public int PageId { get; set; }
    }
}
