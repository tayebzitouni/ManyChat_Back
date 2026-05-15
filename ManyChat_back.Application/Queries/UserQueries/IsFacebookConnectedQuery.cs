using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;

namespace ManyChat_back.Application.Queries.UserQueries
{
    public class IsFacebookConnectedQuery : IRequest<ResponseDto<bool>>
    {
        public string UserId { get; set; } = null!;
    }
}