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
    public class DeleteRateHandler : IRequestHandler<DeleteRateCommand, ResponseDto<string>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteRateHandler> _logger;

        public DeleteRateHandler(IUnitOfWork unitOfWork, ILogger<DeleteRateHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ResponseDto<string>> Handle(DeleteRateCommand request, CancellationToken cancellationToken)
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

            var result = _unitOfWork.Rates.DeleteItem(entity);
            if (!result.IsSuccess)
            {
                _logger.LogError("Failed to delete rate (Id: {Id})", request.Id);
                return new ResponseDto<string>
                {
                    IsSuccess = false,
                    Message = "Failed to delete rate",
                    StatusCode = 400
                };
            }

            await _unitOfWork.SaveChangesAsync();

            return new ResponseDto<string>
            {
                IsSuccess = true,
                Message = "Rate deleted successfully",
                StatusCode = 200
            };
        }
    }
}
