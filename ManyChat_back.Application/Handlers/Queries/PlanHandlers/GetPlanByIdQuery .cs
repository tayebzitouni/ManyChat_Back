using AutoMapper;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.PlanDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Application.Queries.PlanQueries;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Handlers.Queries.PlanHandlers
{
    public class GetPlanByIdHandler : IRequestHandler<GetPlanByIdQuery, ResponseDto<PlanGetDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetPlanByIdHandler> _logger;

        public GetPlanByIdHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<GetPlanByIdHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponseDto<PlanGetDto>> Handle(GetPlanByIdQuery request, CancellationToken cancellationToken)
        {
            var plan = await _unitOfWork.Plans.GetItemWithExs(
                p => p.Id == request.Id,
                new[] { "Discounts" } // Include Discounts if related entity exists
            );

            if (plan == null)
            {
                _logger.LogWarning("Plan with ID {Id} not found", request.Id);
                return new ResponseDto<PlanGetDto>
                {
                    IsSuccess = false,
                    Message = "Plan not found",
                    StatusCode = 404
                };
            }

            var dto = _mapper.Map<PlanGetDto>(plan);

            return new ResponseDto<PlanGetDto>
            {
                IsSuccess = true,
                Message = "Plan retrieved successfully",
                Data = dto,
                StatusCode = 200
            };
        }
    }
}
