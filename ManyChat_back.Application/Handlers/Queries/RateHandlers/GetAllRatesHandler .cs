using AutoMapper;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.ContactUsDtos;
using ManyChat_back.Application.DTOS.RateDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Application.Queries.RateQueries;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Handlers.Queries.RateHandlers
{
    public class GetAllRatesHandler : IRequestHandler<GetAllRatesQuery, ResponseDto<ResultPagination<IEnumerable<RateGetDto>>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetAllRatesHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ResponseDto<ResultPagination<IEnumerable<RateGetDto>>>> Handle(GetAllRatesQuery request, CancellationToken cancellationToken)
        {
            var (data, totalCount) = await _unitOfWork.Rates.GetAllWithPaginationAsync(
                request.PageNumber,
                request.PageSize,
                orderBy: q => q.OrderByDescending(r => r.CreatedAt)
            );

            var dto = _mapper.Map<IEnumerable<RateGetDto>>(data);

            return new ResponseDto<ResultPagination<IEnumerable<RateGetDto>>>
            {
                IsSuccess = true,
                Data = new ResultPagination<IEnumerable<RateGetDto>>
                {
                    Data = dto,
                    Page = request.PageNumber,
                    PageSize = request.PageSize,
                    TotalCount = totalCount
                },
                Message = "Rates fetched successfully",
                StatusCode = 200
            };
        }
    }
}
