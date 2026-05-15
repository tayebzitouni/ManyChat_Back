using AutoMapper;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.SubscriberDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Application.Queries.SubscriberQueries;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ManyChat_back.Application.Handlers.Queries.SubscriberHandlers
{
    public class GetAllSubscribersHandler
        : IRequestHandler<
            GetAllSubscribersQuery,
            ResponseDto<ResultPagination<IEnumerable<SubscriberGetDto>>>
        >
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllSubscribersHandler> _logger;

        public GetAllSubscribersHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<GetAllSubscribersHandler> logger
        )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponseDto<ResultPagination<IEnumerable<SubscriberGetDto>>>> Handle(
            GetAllSubscribersQuery request,
            CancellationToken cancellationToken
        )
        {
            var subscribers = await _unitOfWork.Subscribers.GetAllWithPaginationAsync(
                request.PageNumber,
                request.PageSize
            );

            if (subscribers.Data == null || subscribers.Data.Count == 0)
            {
                _logger.LogInformation("No subscribers found");
                return new ResponseDto<ResultPagination<IEnumerable<SubscriberGetDto>>>
                {
                    IsSuccess = false,
                    Message = "No subscribers found",
                    StatusCode = 404,
                };
            }

            var result = _mapper.Map<IEnumerable<SubscriberGetDto>>(subscribers.Data);
            return new ResponseDto<ResultPagination<IEnumerable<SubscriberGetDto>>>
            {
                IsSuccess = true,
                Message = "Subscribers retrieved successfully",
                Data = new ResultPagination<IEnumerable<SubscriberGetDto>>
                {
                    Data = result,
                    Page = request.PageNumber,
                    PageSize = request.PageSize,
                    TotalCount = subscribers.TotalCount,
                },
                StatusCode = 200,
            };
        }
    }
}
