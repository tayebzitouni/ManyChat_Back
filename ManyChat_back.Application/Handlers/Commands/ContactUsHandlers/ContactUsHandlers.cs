using AutoMapper;
using ManyChat_back.Application.Commands.ContactUsCommands;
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

namespace ManyChat_back.Application.Handlers.Commands.NewFolder
{
    public class CreateContactUsHandler : IRequestHandler<CreateContactUsCommand, ResponseDto<string>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateContactUsHandler> _logger;

        public CreateContactUsHandler(IUnitOfWork unitOfWork, IMapper mapper, ILogger<CreateContactUsHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponseDto<string>> Handle(CreateContactUsCommand request, CancellationToken cancellationToken)
        {
            var entity = _mapper.Map<ContactUs>(request);
            var result = await _unitOfWork.ContactUs.CreateItemAsync(entity);

            if (!result.IsSuccess)
            {
                _logger.LogError("Failed to create contact message: {Message}", result.Message);
                return new ResponseDto<string>
                {
                    IsSuccess = false,
                    Message = "Failed to send contact message",
                    StatusCode = 400
                };
            }

            await _unitOfWork.SaveChangesAsync();

            return new ResponseDto<string>
            {
                IsSuccess = true,
                Message = "Message sent successfully",
                Data = "Contact message saved",
                StatusCode = 201
            };
        }
    }
}
