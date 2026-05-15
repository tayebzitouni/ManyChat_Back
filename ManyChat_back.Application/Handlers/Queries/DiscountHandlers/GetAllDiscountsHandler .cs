using AutoMapper;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.DiscountDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Application.Queries.DiscountQueries;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Handlers.Queries.DiscountHandlers
{
    public class GetAllDiscountsHandler : IRequestHandler<GetAllDiscountsQuery, ResponseDto<ResultPagination<IEnumerable<DiscountGetDto>>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllDiscountsHandler> _logger;

        public GetAllDiscountsHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetAllDiscountsHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponseDto<ResultPagination<IEnumerable<DiscountGetDto>>>> Handle(GetAllDiscountsQuery request, CancellationToken cancellationToken)
        {
            var result = await _unitOfWork.Discounts.GetAllWithPaginationAsync(request.PageNumber, request.PageSize, new[] { "Plan" });

            if (result.Data == null || result.Data.Count == 0)
            {
                return new ResponseDto<ResultPagination<IEnumerable<DiscountGetDto>>>
                {
                    IsSuccess = false,
                    Message = "No discounts found",
                    StatusCode = 404
                };
            }

            var dto = _mapper.Map<IEnumerable<DiscountGetDto>>(result.Data);

            return new ResponseDto<ResultPagination<IEnumerable<DiscountGetDto>>>
            {
                IsSuccess = true,
                Message = "Discounts retrieved successfully",
                Data = new ResultPagination<IEnumerable<DiscountGetDto>>
                {
                    Data = dto,
                    TotalCount = result.TotalCount,
                    Page = request.PageNumber,
                    PageSize = request.PageSize
                },
                StatusCode = 200
            };
        }
    }
}
