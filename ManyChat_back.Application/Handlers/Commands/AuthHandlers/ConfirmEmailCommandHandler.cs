using ManyChat_back.Application.Commands.AuthCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.Common.IRepositories;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ManyChat_back.Application.Handlers.Commands.AuthHandlers
{
    public class ConfirmEmailCommandHandler
        : IRequestHandler<ConfirmEmailCommand, ResponseDto<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthRepository _authRepository;
        private readonly ILogger<ConfirmEmailCommandHandler> _logger;

        public ConfirmEmailCommandHandler(
            IUnitOfWork unitOfWork,
            IAuthRepository authRepository,
            ILogger<ConfirmEmailCommandHandler> logger
        )
        {
            _unitOfWork = unitOfWork;
            _authRepository = authRepository;
            _logger = logger;
        }

        public async Task<ResponseDto<bool>> Handle(
            ConfirmEmailCommand request,
            CancellationToken cancellationToken
        )
        {
            // get user with mail
            var user = await _unitOfWork.Users.GetItemWithExs(e => e.Email == request.Email);

            if (user == null)
            {
                _logger.LogWarning(
                    "Email confirmation attempt for non-existent email: {Email}",
                    request.Email
                );
                return new ResponseDto<bool>
                {
                    Data = false,
                    IsSuccess = false,
                    Message = "Invalid email or token",
                    StatusCode = 400,
                };
            }
            // check if user is already confirmed
            if (user.EmailConfirmed)
            {
                _logger.LogWarning(
                    "Email confirmation attempt for already confirmed email: {Email}",
                    request.Email
                );
                return new ResponseDto<bool>
                {
                    Data = false,
                    IsSuccess = false,
                    Message = "User already confirmed",
                    StatusCode = 400,
                };
            }

            var result = await _authRepository.ConfirmEmail(request.Email, request.Token);

            if (result.IsSuccess)
            {
                _logger.LogInformation(
                    "Email confirmed successfully for email: {Email}",
                    request.Email
                );
                return new ResponseDto<bool>
                {
                    Data = true,
                    IsSuccess = true,
                    Message = "Email confirmed successfully",
                    StatusCode = 200,
                };
            }
            else
            {
                _logger.LogWarning("Email confirmation failed for email: {Email}", request.Email);
                return new ResponseDto<bool>
                {
                    Data = false,
                    IsSuccess = false,
                    Message = "Email confirmation failed",
                    StatusCode = 400,
                };
            }
        }
    }
}
