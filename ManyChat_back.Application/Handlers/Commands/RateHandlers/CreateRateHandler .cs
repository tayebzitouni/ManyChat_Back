using AutoMapper;
using ManyChat_back.Application.Commands.RateCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.RateDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Core.Entities;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Handlers.Commands.RateHandlers
{
    public class CreateRateHandler : IRequestHandler<CreateRateCommand, ResponseDto<string>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateRateHandler> _logger;

        public CreateRateHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreateRateHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponseDto<string>> Handle(CreateRateCommand request, CancellationToken cancellationToken)
        {
            var rate = _mapper.Map<Rate>(request);

            var result = await _unitOfWork.Rates.CreateItemAsync(rate);
            if (!result.IsSuccess)
            {
                _logger.LogError("Failed to create rate: {Message}", result.Message);
                return new ResponseDto<string>
                {
                    IsSuccess = false,
                    Message = "Failed to create rate",
                    StatusCode = 400
                };
            }

            await _unitOfWork.SaveChangesAsync();

            return new ResponseDto<string>
            {
                IsSuccess = true,
                Message = "Rate created successfully",
                StatusCode = 201
            };
        }
    }
}
