using AutoMapper;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.RateDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Application.Queries.RateQueries;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Handlers.Queries.RateHandlers
{
    public class GetRateByIdHandler : IRequestHandler<GetRateByIdQuery, ResponseDto<RateGetDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public GetRateByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<ResponseDto<RateGetDto>> Handle(GetRateByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Rates.GetItemWithExs(x => x.Id == request.Id);
            if (entity == null)
            {
                return new ResponseDto<RateGetDto>
                {
                    IsSuccess = false,
                    Message = "Rate not found",
                    StatusCode = 404
                };
            }

            var dto = _mapper.Map<RateGetDto>(entity);

            return new ResponseDto<RateGetDto>
            {
                IsSuccess = true,
                Data = dto,
                Message = "Rate fetched successfully",
                StatusCode = 200
            };
        }
    }
}
