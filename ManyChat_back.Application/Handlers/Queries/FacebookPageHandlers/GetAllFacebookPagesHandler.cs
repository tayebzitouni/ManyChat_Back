using AutoMapper;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.FacebookPageDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Application.Queries.FacebookPageQueries;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ManyChat_back.Application.Handlers.Queries.FacebookPageHandlers
{
    public class GetAllFacebookPagesHandler
        : IRequestHandler<
            GetAllFacebookPagesQuery,
            ResponseDto<ResultPagination<IEnumerable<FacebookPageGetDto>>>
        >
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllFacebookPagesHandler> _logger;

        public GetAllFacebookPagesHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<GetAllFacebookPagesHandler> logger
        )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponseDto<ResultPagination<IEnumerable<FacebookPageGetDto>>>> Handle(
            GetAllFacebookPagesQuery request,
            CancellationToken cancellationToken
        )
        {
            var pages = await _unitOfWork.FacebookPages.GetAllWithPaginationAsync(
                request.PageNumber,
                request.PageSize
            );

            if (pages.Data == null || pages.Data.Count == 0)
                return new ResponseDto<ResultPagination<IEnumerable<FacebookPageGetDto>>>
                {
                    IsSuccess = false,
                    Message = "No Facebook pages found",
                    StatusCode = 404,
                };

            var result = _mapper.Map<IEnumerable<FacebookPageGetDto>>(pages.Data);
            return new ResponseDto<ResultPagination<IEnumerable<FacebookPageGetDto>>>
            {
                IsSuccess = true,
                Message = "Facebook pages retrieved successfully",
                Data = new ResultPagination<IEnumerable<FacebookPageGetDto>>
                {
                    Data = result,
                    Page = request.PageNumber,
                    PageSize = request.PageSize,
                    TotalCount = pages.TotalCount,
                },
                StatusCode = 200,
            };
        }
    }
}
