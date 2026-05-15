using AutoMapper;
using ManyChat_back.Application.Commands.UserCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.UsersDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ManyChat_back.Application.Handlers.Commands.UserHandlers
{
    public class UpdateUserHandler : IRequestHandler<UpdateUserCommand, ResponseDto<UserDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateUserHandler> _logger;

        public UpdateUserHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<UpdateUserHandler> logger
        )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ResponseDto<UserDto>> Handle(
            UpdateUserCommand request,
            CancellationToken cancellationToken
        )
        {
            var user = await _unitOfWork.Users.GetItemWithExs(e => e.Id == request.UserId);
            
            if (user == null)
            {
                _logger.LogWarning("User with ID {UserId} not found", request.UserId);
                return new ResponseDto<UserDto>
                {
                    Message = "User not found",
                    IsSuccess = false,
                    StatusCode = 404
                };
            }

            _mapper.Map(request, user);
            var result = _unitOfWork.Users.UpdateItem(user);

            if (!result.IsSuccess)
            {
                _logger.LogError("Failed to update user: {Message}", result.Message);
                return new ResponseDto<UserDto>
                {
                    Message = "Failed to update user",
                    IsSuccess = false,
                    StatusCode = 400
                };
            }

            await _unitOfWork.SaveChangesAsync();

            return new ResponseDto<UserDto>
            {
                Message = "User updated successfully",
                IsSuccess = true,
                StatusCode = 200,
                Data = _mapper.Map<UserDto>(user)
            };
        }
    }
}
