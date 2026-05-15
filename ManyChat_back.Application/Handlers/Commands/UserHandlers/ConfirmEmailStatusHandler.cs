using ManyChat_back.Application.Commands.UserCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ManyChat_back.Application.Handlers.Commands.UserHandlers
{
    public class ConfirmEmailStatusHandler : IRequestHandler<ConfirmEmailStatusCommand, ResponseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ConfirmEmailStatusHandler> _logger;

        public ConfirmEmailStatusHandler(
            IUnitOfWork unitOfWork,
            ILogger<ConfirmEmailStatusHandler> logger
        )
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ResponseDto> Handle(
            ConfirmEmailStatusCommand request,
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

            if (user.EmailConfirmed)
            {
                _logger.LogWarning("Email is already confirmed for user {UserId}", request.UserId);
                return new ResponseDto
                {
                    Message = "Email is already confirmed",
                    IsSuccess = false,
                    StatusCode = 400
                };
            }

            user.EmailConfirmed = true;
            var result = _unitOfWork.Users.UpdateItem(user);

            if (!result.IsSuccess)
            {
                _logger.LogError("Failed to confirm email: {Message}", result.Message);
                return new ResponseDto
                {
                    Message = result.Message ?? "Failed to confirm email",
                    IsSuccess = false,
                    StatusCode = 400
                };
            }

            await _unitOfWork.SaveChangesAsync();

            return new ResponseDto
            {
                Message = "Email confirmed successfully",
                IsSuccess = true,
                StatusCode = 200
            };
        }
    }
}
