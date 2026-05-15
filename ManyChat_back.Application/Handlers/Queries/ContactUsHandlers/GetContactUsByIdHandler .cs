using AutoMapper;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.ContactUsDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Application.Queries.ContactUsQueries;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Handlers.Queries.ContactUsHandlers
{
    public class GetContactUsByIdHandler : IRequestHandler<GetContactUsByIdQuery, ResponseDto<ContactUsGetDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetContactUsByIdHandler> _logger;

        public GetContactUsByIdHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetContactUsByIdHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponseDto<ContactUsGetDto>> Handle(GetContactUsByIdQuery request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.ContactUs.GetItemWithExs(i => i.Id==request.Id);

            if (entity == null)
            {
                return new ResponseDto<ContactUsGetDto>
                {
                    IsSuccess = false,
                    Message = "Contact message not found",
                    StatusCode = 404
                };
            }

            return new ResponseDto<ContactUsGetDto>
            {
                IsSuccess = true,
                Message = "Contact message retrieved successfully",
                Data = _mapper.Map<ContactUsGetDto>(entity),
                StatusCode = 200
            };
        }
    }
}
