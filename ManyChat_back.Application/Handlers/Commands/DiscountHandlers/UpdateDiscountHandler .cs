using AutoMapper;
using ManyChat_back.Application.Commands.DiscountCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Handlers.Commands.DiscountHandlers
{
    public class UpdateDiscountHandler : IRequestHandler<UpdateDiscountCommand, ResponseDto<string>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateDiscountHandler> _logger;

        public UpdateDiscountHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdateDiscountHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponseDto<string>> Handle(UpdateDiscountCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Discounts.FindById(request.Id);

            if (entity == null)
            {
                return new ResponseDto<string>
                {
                    IsSuccess = false,
                    Message = "Discount not found",
                    StatusCode = 404
                };
            }

            _mapper.Map(request.Discount, entity);
            _unitOfWork.Discounts.UpdateItem(entity);
            await _unitOfWork.SaveChangesAsync();

            return new ResponseDto<string>
            {
                IsSuccess = true,
                Message = "Discount updated successfully",
                StatusCode = 200
            };
        }
    }
}
