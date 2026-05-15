using AutoMapper;
using ManyChat_back.Application.Commands.RateCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Handlers.Commands.RateHandlers
{
    public class UpdateRateHandler : IRequestHandler<UpdateRateCommand, ResponseDto<string>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateRateHandler> _logger;

        public UpdateRateHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdateRateHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponseDto<string>> Handle(UpdateRateCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Rates.GetItemWithExs(x => x.Id == request.Id);
            if (entity == null)
            {
                return new ResponseDto<string>
                {
                    IsSuccess = false,
                    Message = "Rate not found",
                    StatusCode = 404
                };
            }

            entity.UserName = request.UserName;
            entity.Email = request.Email;
            entity.Comment = request.Comment;
            entity.Stars = request.Stars;
            entity.IsActive = request.IsActive;

            var result = _unitOfWork.Rates.UpdateItem(entity);
            if (!result.IsSuccess)
            {
                _logger.LogError("Failed to update rate (Id: {Id})", request.Id);
                return new ResponseDto<string>
                {
                    IsSuccess = false,
                    Message = "Failed to update rate",
                    StatusCode = 400
                };
            }

            await _unitOfWork.SaveChangesAsync();

            return new ResponseDto<string>
            {
                IsSuccess = true,
                Message = "Rate updated successfully",
                StatusCode = 200
            };
        }
    }
}
