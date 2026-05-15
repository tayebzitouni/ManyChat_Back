using ManyChat_back.Application.Commands.UserCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.Common.IRepositories;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ManyChat_back.Application.Handlers.Commands.UserHandlers
{
    public class UpdatePasswordHandler : IRequestHandler<UpdatePasswordCommand, ResponseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthRepository _authRepository;
        private readonly ILogger<UpdatePasswordHandler> _logger;

        public UpdatePasswordHandler(
            IUnitOfWork unitOfWork,
            IAuthRepository authRepository,
            ILogger<UpdatePasswordHandler> logger
        )
        {
            _unitOfWork = unitOfWork;
            _authRepository = authRepository;
            _logger = logger;
        }

        public async Task<ResponseDto> Handle(
            UpdatePasswordCommand request,
            CancellationToken cancellationToken
        )
        {
            var user = await _unitOfWork.Users.GetItemWithExs(e => e.Id == request.UserId);

            if (user == null)
            {
                _logger.LogWarning("User with ID {UserId} not found", request.UserId);
                return new ResponseDto
                {
                    Message = "User not found",
                    IsSuccess = false,
                    StatusCode = 404
                };
            }

            var result = await _authRepository.ChangePassword(
                user,
                request.OldPassword,
                request.NewPassword
            );

            if (!result.IsSuccess)
            {
                _logger.LogError("Failed to update password: {Message}", result.Message);
                return new ResponseDto
                {
                    Message = result.Message ?? "Failed to update password",
                    IsSuccess = false,
                    StatusCode = 400
                };
            }

            return new ResponseDto
            {
                Message = "Password updated successfully",
                IsSuccess = true,
                StatusCode = 200
            };
        }
    }
}
