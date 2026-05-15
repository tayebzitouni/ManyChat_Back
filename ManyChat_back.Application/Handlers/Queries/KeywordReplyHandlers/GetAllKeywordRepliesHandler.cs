using AutoMapper;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.KeywordReplyDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Application.Queries.KeywordReplyQueries;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ManyChat_back.Application.Handlers.Queries.KeywordReplyHandlers
{
    public class GetAllKeywordRepliesHandler
        : IRequestHandler<
            GetAllKeywordRepliesQuery,
            ResponseDto<ResultPagination<IEnumerable<KeywordReplyGetDto>>>
        >
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllKeywordRepliesHandler> _logger;

        public GetAllKeywordRepliesHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<GetAllKeywordRepliesHandler> logger
        )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponseDto<ResultPagination<IEnumerable<KeywordReplyGetDto>>>> Handle(
            GetAllKeywordRepliesQuery request,
            CancellationToken cancellationToken
        )
        {
            var replies = await _unitOfWork.KeywordReplies.GetAllWithPaginationAsync(
                request.PageNumber,
                request.PageSize
            );

            if (replies.Data == null || replies.Data.Count == 0)
                return new ResponseDto<ResultPagination<IEnumerable<KeywordReplyGetDto>>>
                {
                    IsSuccess = false,
                    Message = "No keyword replies found",
                    StatusCode = 404,
                };

            var result = _mapper.Map<IEnumerable<KeywordReplyGetDto>>(replies.Data);
            return new ResponseDto<ResultPagination<IEnumerable<KeywordReplyGetDto>>>
            {
                IsSuccess = true,
                Message = "Keyword replies retrieved successfully",
                Data = new ResultPagination<IEnumerable<KeywordReplyGetDto>>
                {
                    Data = result,
                    Page = request.PageNumber,
                    PageSize = request.PageSize,
                    TotalCount = replies.TotalCount,
                },
                StatusCode = 200,
            };
        }
    }
}
