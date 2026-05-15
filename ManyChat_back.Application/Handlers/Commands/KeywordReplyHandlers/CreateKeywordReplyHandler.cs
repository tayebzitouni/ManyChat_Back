using AutoMapper;
using ManyChat_back.Application.Commands.KeywordReplyCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.KeywordReplyDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Core.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ManyChat_back.Application.Handlers.Commands.KeywordReplyHandlers
{
    public class CreateKeywordReplyHandler
        : IRequestHandler<CreateKeywordReplyCommand, ResponseDto<KeywordReplyGetDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateKeywordReplyHandler> _logger;

        public CreateKeywordReplyHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CreateKeywordReplyHandler> logger
        )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponseDto<KeywordReplyGetDto>> Handle(
            CreateKeywordReplyCommand request,
            CancellationToken cancellationToken
        )
        {
            var entity = _mapper.Map<KeywordReply>(request);
            var result = await _unitOfWork.KeywordReplies.CreateItemAsync(entity);

            if (!result.IsSuccess)
            {
                _logger.LogError("Failed to create keyword reply: {Message}", result.Message);
                return new ResponseDto<KeywordReplyGetDto>
                {
                    IsSuccess = false,
                    Message = "Failed to create keyword reply",
                    StatusCode = 400,
                };
            }

            await _unitOfWork.SaveChangesAsync();

            return new ResponseDto<KeywordReplyGetDto>
            {
                IsSuccess = true,
                Message = "Keyword reply created successfully",
                Data = _mapper.Map<KeywordReplyGetDto>(entity),
                StatusCode = 201,
            };
        }
    }
}
