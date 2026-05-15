using ManyChat_back.Application.Commands.AuthCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.Common.IRepositories;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace ManyChat_back.Application.Handlers.Commands.AuthHandlers
{
    public class ForgotPasswordCommandHandler : IRequestHandler<ForgotPasswordCommand, ResponseDto>
    {
        private readonly ILogger<ForgotPasswordCommandHandler> _logger;
        private readonly IAuthRepository _authRepository;
        private readonly IEmailService _emailService;
        private readonly IUnitOfWork _unitOfWork;
        private IConfiguration _configuration;

        public ForgotPasswordCommandHandler(
            ILogger<ForgotPasswordCommandHandler> logger,
            IAuthRepository authRepository,
            IEmailService emailService,
            IUnitOfWork unitOfWork,
            IConfiguration configuration
        )
        {
            _logger = logger;
            _authRepository = authRepository;
            _emailService = emailService;
            _unitOfWork = unitOfWork;
            _configuration = configuration;
        }

        public async Task<ResponseDto> Handle(
            ForgotPasswordCommand request,
            CancellationToken cancellationToken
        )
        {
            var checkUser = await _unitOfWork.Users.GetItemWithExs(e => e.Email == request.Email);
            if (checkUser == null)
            {
                _logger.LogWarning(
                    "Forgot password attempt for non-existent email: {Email}",
                    request.Email
                );
                return new ResponseDto
                {
                    IsSuccess = true,
                    Message = "If the email is registered, a password reset link will be sent.",
                    StatusCode = 200,
                };
            }

            var gerateToken = await _authRepository.GenrateTokenResetPassword(checkUser);

            var resetLink =
                $"{_configuration["LinkFront"]}?email={request.Email}&token={Uri.EscapeDataString(gerateToken)}";

            await _emailService.SendEmailAsync(
                request.Email,
                "Reset your password",
                "Reset Password",
                resetLink,
                "Reset Password",
                "Please reset your password by clicking the button below",
                checkUser.FullName
            );

            _logger.LogInformation("Password reset email sent to: {Email}", request.Email);

            return new ResponseDto
            {
                IsSuccess = true,
                Message = "If the email is registered, a password reset link will be sent.",
                StatusCode = 200,
            };
        }
    }
}
