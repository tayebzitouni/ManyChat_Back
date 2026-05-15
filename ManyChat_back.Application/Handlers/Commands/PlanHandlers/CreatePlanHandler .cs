using AutoMapper;
using ManyChat_back.Application.Commands.PlanCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Core.Entities;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Handlers.Commands.PlanHandlers
{
    public class CreatePlanHandler : IRequestHandler<CreatePlanCommand, ResponseDto<string>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreatePlanHandler> _logger;

        public CreatePlanHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreatePlanHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponseDto<string>> Handle(CreatePlanCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<Plan>(request.Plan);
            var result = await _unitOfWork.Plans.CreateItemAsync(entity);

            if (!result.IsSuccess)
            {
                _logger.LogError("Failed to create plan: {Message}", result.Message);
                return new ResponseDto<string>
                {
                    IsSuccess = false,
                    Message = "Failed to create plan",
                    StatusCode = 400
                };
            }

            await _unitOfWork.SaveChangesAsync();

            return new ResponseDto<string>
            {
                IsSuccess = true,
                Message = "Plan created successfully",
                Data = "Plan added successfully",
                StatusCode = 201
            };
        }
    }
}
