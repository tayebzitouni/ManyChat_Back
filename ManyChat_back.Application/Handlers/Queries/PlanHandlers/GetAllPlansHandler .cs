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
    public class GetAllPlansHandler : IRequestHandler<GetAllPlansQuery, ResponseDto<ResultPagination<IEnumerable<PlanGetDto>>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllPlansHandler> _logger;

        public GetAllPlansHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetAllPlansHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponseDto<ResultPagination<IEnumerable<PlanGetDto>>>> Handle(GetAllPlansQuery request, CancellationToken cancellationToken)
        {
            var plans = await _unitOfWork.Plans.GetAllWithPaginationAsync(request.PageNumber, request.PageSize, new[] { "Discounts" });

            if (plans.Data == null || plans.Data.Count == 0)
            {
                return new ResponseDto<ResultPagination<IEnumerable<PlanGetDto>>>
                {
                    IsSuccess = false,
                    Message = "No plans found",
                    StatusCode = 404
                };
            }

            var result = _mapper.Map<IEnumerable<PlanGetDto>>(plans.Data);

            return new ResponseDto<ResultPagination<IEnumerable<PlanGetDto>>>
            {
                IsSuccess = true,
                Message = "Plans retrieved successfully",
                Data = new ResultPagination<IEnumerable<PlanGetDto>>
                {
                    Data = result,
                    Page = request.PageNumber,
                    PageSize = request.PageSize,
                    TotalCount = plans.TotalCount
                },
                StatusCode = 200
            };
        }
    }
}
