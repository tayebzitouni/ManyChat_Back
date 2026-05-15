using AutoMapper;
using ManyChat_back.Application.Commands.DiscountCommands;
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

namespace ManyChat_back.Application.Handlers.Commands.DiscountHandlers
{
    public class CreateDiscountHandler : IRequestHandler<CreateDiscountCommand, ResponseDto<string>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateDiscountHandler> _logger;

        public CreateDiscountHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreateDiscountHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponseDto<string>> Handle(CreateDiscountCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<Discount>(request.Discount);

            var result = await _unitOfWork.Discounts.CreateItemAsync(entity);
            if (!result.IsSuccess)
            {
                return new ResponseDto<string>
                {
                    IsSuccess = false,
                    Message = "Failed to create discount",
                    StatusCode = 400
                };
            }

            await _unitOfWork.SaveChangesAsync();

            return new ResponseDto<string>
            {
                IsSuccess = true,
                Message = "Discount created successfully",
                StatusCode = 201
            };
        }
    }
}
