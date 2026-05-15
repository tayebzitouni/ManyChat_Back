using AutoMapper;
using ManyChat_back.Application.Commands.MessageCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.MessageDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Core.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ManyChat_back.Application.Handlers.Commands.MessageHandlers
{
    public class CreateMessageHandler
        : IRequestHandler<CreateMessageCommand, ResponseDto<MessageGetDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateMessageHandler> _logger;

        public CreateMessageHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CreateMessageHandler> logger
        )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponseDto<MessageGetDto>> Handle(
            CreateMessageCommand request,
            CancellationToken cancellationToken
        )
        {
            var entity = _mapper.Map<Message>(request);
            var result = await _unitOfWork.Messages.CreateItemAsync(entity);

            if (!result.IsSuccess)
            {
                _logger.LogError("Failed to create message: {Message}", result.Message);
                return new ResponseDto<MessageGetDto>
                {
                    IsSuccess = false,
                    Message = "Failed to create message",
                    StatusCode = 400,
                };
            }

            await _unitOfWork.SaveChangesAsync();

            return new ResponseDto<MessageGetDto>
            {
                IsSuccess = true,
                Message = "Message created successfully",
                Data = _mapper.Map<MessageGetDto>(entity),
                StatusCode = 201,
            };
        }
    }
}
