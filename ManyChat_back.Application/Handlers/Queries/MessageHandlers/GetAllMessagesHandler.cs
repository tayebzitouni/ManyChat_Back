using AutoMapper;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.MessageDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Application.Queries.MessageQueries;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ManyChat_back.Application.Handlers.Queries.MessageHandlers
{
    public class GetAllMessagesHandler
        : IRequestHandler<GetAllMessagesQuery, ResponseDto<ResultPagination<IEnumerable<MessageGetDto>>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllMessagesHandler> _logger;

        public GetAllMessagesHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<GetAllMessagesHandler> logger
        )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponseDto<ResultPagination<IEnumerable<MessageGetDto>>>> Handle(
            GetAllMessagesQuery request,
            CancellationToken cancellationToken
        )
        {
            var messages = await _unitOfWork.Messages.GetAllWithPaginationAsync(
                request.PageNumber,
                request.PageSize
            );

            if (messages.Data == null || messages.Data.Count == 0)
            {
                _logger.LogInformation("No messages found");
                return new ResponseDto<ResultPagination<IEnumerable<MessageGetDto>>>
                {
                    IsSuccess = false,
                    Message = "No messages found",
                    StatusCode = 404,
                };
            }

            var result = _mapper.Map<IEnumerable<MessageGetDto>>(messages.Data);
            return new ResponseDto<ResultPagination<IEnumerable<MessageGetDto>>>
            {
                IsSuccess = true,
                Message = "Messages retrieved successfully",
                Data = new ResultPagination<IEnumerable<MessageGetDto>>
                {
                    Data = result,
                    Page = request.PageNumber,
                    PageSize = request.PageSize,
                    TotalCount = messages.TotalCount,
                },
                StatusCode = 200,
            };
        }
    }
}
