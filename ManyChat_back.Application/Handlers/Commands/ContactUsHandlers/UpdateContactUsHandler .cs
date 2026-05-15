using AutoMapper;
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
    public class UpdateContactUsHandler : IRequestHandler<UpdateContactUsCommand, ResponseDto<string>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateContactUsHandler> _logger;

        public UpdateContactUsHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<UpdateContactUsHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponseDto<string>> Handle(UpdateContactUsCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.ContactUs.GetItemWithExs(x => x.Id == request.Id);

            if (entity == null)
            {
                return new ResponseDto<string>
                {
                    IsSuccess = false,
                    Message = "Message not found",
                    StatusCode = 404
                };
            }

            // Map new values
            entity.FullName = request.FullName;
            entity.Email = request.Email;
            entity.Subject = request.Subject;
            entity.Message = request.Message;

            var updateResult = _unitOfWork.ContactUs.UpdateItem(entity);

            if (!updateResult.IsSuccess)
            {
                _logger.LogError("Failed to update contact message (Id: {Id}): {Message}", request.Id, updateResult.Message);
                return new ResponseDto<string>
                {
                    IsSuccess = false,
                    Message = "Failed to update message",
                    StatusCode = 400
                };
            }

            await _unitOfWork.SaveChangesAsync();

            return new ResponseDto<string>
            {
                IsSuccess = true,
                Message = "Message updated successfully",
                StatusCode = 200
            };
        }
    }
}
