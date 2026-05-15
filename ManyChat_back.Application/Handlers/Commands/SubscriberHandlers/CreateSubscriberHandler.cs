using AutoMapper;
using ManyChat_back.Application.Commands.SubscriberCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.SubscriberDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Core.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ManyChat_back.Application.Handlers.Commands.SubscriberHandlers
{
    public class CreateSubscriberHandler
        : IRequestHandler<CreateSubscriberCommand, ResponseDto<SubscriberGetDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateSubscriberHandler> _logger;

        public CreateSubscriberHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CreateSubscriberHandler> logger
        )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponseDto<SubscriberGetDto>> Handle(
            CreateSubscriberCommand request,
            CancellationToken cancellationToken
        )
        {
            var entity = _mapper.Map<Subscriber>(request);
            var result = await _unitOfWork.Subscribers.CreateItemAsync(entity);

            if (!result.IsSuccess)
            {
                _logger.LogError("Failed to create subscriber: {Message}", result.Message);
                return new ResponseDto<SubscriberGetDto>
                {
                    IsSuccess = false,
                    Message = "Failed to create subscriber",
                    StatusCode = 400,
                };
            }

            await _unitOfWork.SaveChangesAsync();

            return new ResponseDto<SubscriberGetDto>
            {
                IsSuccess = true,
                Message = "Subscriber created successfully",
                Data = _mapper.Map<SubscriberGetDto>(entity),
                StatusCode = 201,
            };
        }
    }
}
