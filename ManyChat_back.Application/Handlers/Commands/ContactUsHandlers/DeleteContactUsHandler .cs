using ManyChat_back.Application.Commands.ContactUsCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Handlers.Commands.ContactUsHandlers
{
    public class DeleteContactUsHandler : IRequestHandler<DeleteContactUsCommand, ResponseDto<string>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteContactUsHandler> _logger;

        public DeleteContactUsHandler(IUnitOfWork unitOfWork, ILogger<DeleteContactUsHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ResponseDto<string>> Handle(DeleteContactUsCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.ContactUs.GetItemWithExs(i => i.Id == request.Id);
            if (entity == null)
            {
                return new ResponseDto<string>
                {
                    IsSuccess = false,
                    Message = "Message not found",
                    StatusCode = 404
                };
            }

            var deleteResult = _unitOfWork.ContactUs.DeleteItem(entity);

            if (!deleteResult.IsSuccess)
            {
                _logger.LogError("Failed to delete contact message (Id: {Id}): {Message}", request.Id, deleteResult.Message);
                return new ResponseDto<string>
                {
                    IsSuccess = false,
                    Message = "Failed to delete contact message",
                    StatusCode = 400
                };
            }

            // persist changes
            await _unitOfWork.SaveChangesAsync();

            return new ResponseDto<string>
            {
                IsSuccess = true,
                Message = "Message deleted successfully",
                StatusCode = 200
            };
        }
    }
}
