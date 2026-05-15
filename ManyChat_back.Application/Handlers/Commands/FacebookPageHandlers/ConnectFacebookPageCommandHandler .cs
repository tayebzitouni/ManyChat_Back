using AutoMapper;
using ManyChat_back.Application.Commands.FacebookPageCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.FacebookPageDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Core.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ManyChat_back.Application.Handlers.Commands.FacebookPageHandlers
{
    public class CreateFacebookPageHandler
        : IRequestHandler<CreateFacebookPageCommand, ResponseDto<FacebookPageGetDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreateFacebookPageHandler> _logger;

        public CreateFacebookPageHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CreateFacebookPageHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponseDto<FacebookPageGetDto>> Handle(
            CreateFacebookPageCommand request,
            CancellationToken cancellationToken)
        {

            var mainClient = await _unitOfWork.MainClients.GetItemWithExs(mc => mc.UserId == request.UserId);

            if (mainClient == null)
            {
                _logger.LogError("MainClient not found for user {UserId}", request.UserId);
                return new ResponseDto<FacebookPageGetDto>
                {
                    IsSuccess = false,
                    Message = "MainClient not found for this user.",
                    StatusCode = 404
                };
            }

            // ✅ Step 2: Map request → entity
            var entity = _mapper.Map<FacebookPage>(request);
            entity.MainClientId = mainClient.Id; // 👈 assign the relationship

            // ✅ Step 3: Save
            var result = await _unitOfWork.FacebookPages.CreateItemAsync(entity);

            if (!result.IsSuccess)
            {
                _logger.LogError("Failed to create Facebook page: {Message}", result.Message);
                return new ResponseDto<FacebookPageGetDto>
                {
                    IsSuccess = false,
                    Message = "Failed to create Facebook page",
                    StatusCode = 400,
                };
            }

            await _unitOfWork.SaveChangesAsync();

            // ✅ Step 4: Return mapped DTO
            return new ResponseDto<FacebookPageGetDto>
            {
                IsSuccess = true,
                Message = "Facebook page created successfully",
                Data = _mapper.Map<FacebookPageGetDto>(entity),
                StatusCode = 201,
            };
        }
    }
}