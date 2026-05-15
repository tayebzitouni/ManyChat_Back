using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ManyChat_back.Application.Commands.AuthCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.Common.IRepositories;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Tabahy.Application.Handlers.Commands
{
    public class ResendConfirmEmailCommandHandler
        : IRequestHandler<ResendConfirmEmailCommand, ResponseDto<bool>>
    {
        private readonly ILogger<ResendConfirmEmailCommandHandler> _logger;

        private readonly IEmailService _emailService;
        private readonly IUnitOfWork _unitOfWork;

        private readonly IAuthRepository _authRepository;
        private readonly IConfiguration _configuration;

        public ResendConfirmEmailCommandHandler(
            ILogger<ResendConfirmEmailCommandHandler> logger,
            IEmailService emailService,
            IUnitOfWork unitOfWork,
            IAuthRepository authRepository,
            IConfiguration configuration
        )
        {
            _logger = logger;
            _emailService = emailService;
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            _authRepository = authRepository;
        }

        public async Task<ResponseDto<bool>> Handle(
            ResendConfirmEmailCommand request,
            CancellationToken cancellationToken
        )
        {
            var user = await _unitOfWork.Users.GetItemWithExs(e => e.Email == request.Email);

            if (user == null)
            {
                _logger.LogWarning(
                    "Email confirmation attempt for non-existent email: {Email}",
                    request.Email
                );
                return new ResponseDto<bool>
                {
                    Data = true,
                    IsSuccess = true,
                    Message = "Email confirmation attempt for non-existent email: " + request.Email,
                    StatusCode = 200,
                };
            }

            if (user.EmailConfirmed)
            {
                _logger.LogWarning(
                    "Email confirmation attempt for already confirmed email: {Email}",
                    request.Email
                );
                return new ResponseDto<bool>
                {
                    Data = true,
                    IsSuccess = true,
                    Message =
                        "Email confirmation attempt for already confirmed email: " + request.Email,
                    StatusCode = 200,
                };
            }

            var now = DateTime.UtcNow;

            if (
                user.LastConfirmationEmailDate == null
                || user.LastConfirmationEmailDate.Value.Date < now.Date
            )
            {
                user.ConfirmationEmailsSentToday = 0;
            }

            if (user.ConfirmationEmailsSentToday >= 10)
            {
                return new ResponseDto<bool>
                {
                    Data = false,
                    IsSuccess = false,
                    Message = "You have reached the daily limit for resending confirmation emails.",
                    StatusCode = 429, // Too Many Requests
                };
            }

            if (
                user.LastConfirmationEmailDate != null
                && (now - user.LastConfirmationEmailDate.Value).TotalMinutes < 1
            )
            {
                return new ResponseDto<bool>
                {
                    Data = false,
                    IsSuccess = false,
                    Message =
                        "Please wait a few minutes before requesting another confirmation email.",
                    StatusCode = 429,
                };
            }

            // generate token
            var generateToken = await _authRepository.GenrateTokenConfirmEmail(user);
            var confirmationLink =
                $"{_configuration["LinkFront"]}/confirm-email?email={user.Email}&token={Uri.EscapeDataString(generateToken)}";

            // send email
            await _emailService.SendEmailAsync(
                user.Email,
                "Confirm your email",
                "confirmation email link",
                confirmationLink,
                "Confirm Email",
                "Please confirm your email by clicking the button below",
                user.FullName
            );

            user.LastConfirmationEmailDate = now;
            user.ConfirmationEmailsSentToday++;

            var result = _unitOfWork.Users.UpdateItem(user);

            if (!result.IsSuccess)
            {
                _logger.LogError("Error updating user: {Email}", request.Email);
                return new ResponseDto<bool>
                {
                    Data = false,
                    IsSuccess = false,
                    Message = "Error updating user: " + request.Email,
                    StatusCode = 500,
                };
            }

            await _unitOfWork.SaveChangesAsync();

            _logger.LogInformation("Email confirmation email sent to: {Email}", request.Email);
            return new ResponseDto<bool>
            {
                Data = true,
                IsSuccess = true,
                Message = "Email confirmation email sent to: " + request.Email,
                StatusCode = 200,
            };
        }
    }
}
