using ManyChat_back.Application.Commands.AuthCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.Common.IRepositories;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging;

namespace ManyChat_back.Application.Handlers.Commands.AuthHandlers
{
    public class ResetPasswordCommandHandler : IRequestHandler<ResetPasswordCommand, ResponseDto>
    {
        private readonly IAuthRepository _authRepository;
        private readonly ILogger<ResetPasswordCommandHandler> _logger;
        private IUnitOfWork _unitOfWork;

        public ResetPasswordCommandHandler(
            IAuthRepository authRepository,
            ILogger<ResetPasswordCommandHandler> logger,
            IUnitOfWork unitOfWork
        )
        {
            _authRepository = authRepository;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<ResponseDto> Handle(
            ResetPasswordCommand request,
            CancellationToken cancellationToken
        )
        {
            var user = await _unitOfWork.Users.GetItemWithExs(e => e.Email == request.Email);

            if (user == null)
            {
                _logger.LogWarning(
                    "Password reset attempt for non-existent email: {Email}",
                    request.Email
                );
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = "Invalid email or token.",
                    StatusCode = 400,
                };
            }

            var result = await _authRepository.ResetPassword(
                user,
                request.Token,
                request.NewPassword
            );
            if (result.IsSuccess)
            {
                _logger.LogInformation(
                    "Password reset successfully for email: {Email}",
                    request.Email
                );
                return new ResponseDto
                {
                    IsSuccess = true,
                    Message = "Password has been reset successfully.",
                    StatusCode = 200,
                };
            }
            else
            {
                _logger.LogWarning(
                    "Password reset failed for email: {Email}. Errors: {Errors}",
                    request.Email,
                    result.Message
                );
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = "Password reset failed. " + result.Message,
                    StatusCode = 400,
                };
            }
        }
    }
}
