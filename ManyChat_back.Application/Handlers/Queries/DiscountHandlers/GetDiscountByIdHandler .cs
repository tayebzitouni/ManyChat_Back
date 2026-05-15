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
    public class GetDiscountByIdHandler : IRequestHandler<GetDiscountByIdQuery, ResponseDto<DiscountGetDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetDiscountByIdHandler> _logger;

        public GetDiscountByIdHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetDiscountByIdHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponseDto<DiscountGetDto>> Handle(GetDiscountByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Discounts.GetItemWithExs(x => x.Id == request.Id, new[] { "Plan" });

            if (entity == null)
            {
                return new ResponseDto<DiscountGetDto>
                {
                    IsSuccess = false,
                    Message = "Discount not found",
                    StatusCode = 404
                };
            }

            var dto = _mapper.Map<DiscountGetDto>(entity);

            return new ResponseDto<DiscountGetDto>
            {
                IsSuccess = true,
                Message = "Discount retrieved successfully",
                Data = dto,
                StatusCode = 200
            };
        }
    }
}
