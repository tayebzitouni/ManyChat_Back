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
    public class GetAllContactUsHandler : IRequestHandler<GetAllContactUsQuery, ResponseDto<ResultPagination<IEnumerable<ContactUsGetDto>>>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetAllContactUsHandler> _logger;

        public GetAllContactUsHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<GetAllContactUsHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponseDto<ResultPagination<IEnumerable<ContactUsGetDto>>>> Handle(GetAllContactUsQuery request, CancellationToken cancellationToken)
        {
            var contactMessages = await _unitOfWork.ContactUs.GetAllWithPaginationAsync(request.PageNumber, request.PageSize);

            if (contactMessages.Data == null || contactMessages.Data.Count == 0)
            {
                return new ResponseDto<ResultPagination<IEnumerable<ContactUsGetDto>>>
                {
                    IsSuccess = false,
                    Message = "No contact messages found",
                    StatusCode = 404
                };
            }

            var result = _mapper.Map<IEnumerable<ContactUsGetDto>>(contactMessages.Data);

            return new ResponseDto<ResultPagination<IEnumerable<ContactUsGetDto>>>
            {
                IsSuccess = true,
                Message = "Contact messages retrieved successfully",
                Data = new ResultPagination<IEnumerable<ContactUsGetDto>>
                {
                    Data = result,
                    Page = request.PageNumber,
                    PageSize = request.PageSize,
                    TotalCount = contactMessages.TotalCount
                },
                StatusCode = 200
            };
        }
    }
}
