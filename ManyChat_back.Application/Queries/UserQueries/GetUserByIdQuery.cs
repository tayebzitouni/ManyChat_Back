using ManyChat_back.Application.DTOS.UsersDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;

namespace ManyChat_back.Application.Queries.UserQueries
{
    public class GetUserByIdQuery : IRequest<ResponseDto<UserDto>>
    {
        public string UserId { get; set; }
    }
}
