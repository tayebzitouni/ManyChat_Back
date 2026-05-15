using ManyChat_back.Application.DTOS.MessageDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;

namespace ManyChat_back.Application.Queries.MessageQueries
{
    public class GetAllMessagesQuery
        : IRequest<ResponseDto<ResultPagination<IEnumerable<MessageGetDto>>>>
    {
        private int _pageNumber = 1;
        private int _pageSize = 10;
        private const int MaxPageSize = 100;

        public int PageNumber
        {
            get => _pageNumber;
            set => _pageNumber = value;
        }
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
        }
    }
}
