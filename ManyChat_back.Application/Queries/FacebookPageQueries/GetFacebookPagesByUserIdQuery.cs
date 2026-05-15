using ManyChat_back.Application.DTOS.FacebookPageDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;

namespace ManyChat_back.Application.Queries.FacebookPageQueries
{
    public class GetFacebookPagesByUserIdQuery : IRequest<ResponseDto<List<FacebookPageGetDto>>>
    {
        public string UserId { get; set; } = null!;
    }
}