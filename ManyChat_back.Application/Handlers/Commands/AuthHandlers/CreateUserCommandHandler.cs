using AutoMapper;
using ManyChat_back.Application.Commands.AuthCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.Common.IRepositories;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Core.Entities;
using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using static ManyChat_back.Core.Types.AllEnums;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Tabahy.Application.Handlers.Commands.AuthHandlers
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, ResponseDto>
    {
        private readonly ILogger<CreateUserCommandHandler> _logger;
        private IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAuthRepository _authRepository;

        private readonly IEmailService _emailService;
        private readonly IConfiguration _configuration;

        public CreateUserCommandHandler(
            ILogger<CreateUserCommandHandler> logger,
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IAuthRepository authRepository,
            IEmailService emailService,
            IConfiguration configuration
        )
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _authRepository = authRepository;
            _emailService = emailService;
            _configuration = configuration;
        }

        public async Task<ResponseDto> Handle(
            CreateUserCommand request,
            CancellationToken cancellationToken
        )
        {
            var user = _mapper.Map<ApplicationUser>(request);

            var role = request.UserType == TypeUser.Employee ? "Employee" : "NormalUser";

            var result = await _authRepository.CreateUserAsync(user, request.Password, role);

            if (result.Succeeded)
            {
                if (request.UserType == TypeUser.NormalUser)
                {
                    var mainClient = new MainClient
                    {
                        UserId = user.Id,
                        FacebookAccessToken = "",
                        FaceBookLongAccessToken = "",
                        FacebookAccessTokenExpiredAt = null,
                        IsDeleted = false,
                    };
                    user.MainClient = mainClient;
                    var resultUpdate = _unitOfWork.Users.UpdateItem(user);
                    if (!resultUpdate.IsSuccess)
                    {
                        _logger.LogError("Error updating user: {Errors}", result.Errors);
                        return new ResponseDto
                        {
                            IsSuccess = false,
                            Message = "Error updating user: " + result.Errors,
                        };
                    }
                    await _unitOfWork.SaveChangesAsync();
                }

                _logger.LogInformation("User created successfully: {Email}", user.Email);
                var token = await _authRepository.GenrateTokenConfirmEmail(user);
                var confirmationLink =
                    $"{_configuration["LinkFront"]}/confirm-email?email={user.Email}&token={Uri.EscapeDataString(token)}";

                await _emailService.SendEmailAsync(
                    user.Email,
                    "Confirm your email",
                    "confirmaton email link",
                    confirmationLink,
                    "Confirm Email",
                    "please confirm your email by clicking the button below",
                    user.FullName
                );

                return new ResponseDto
                {
                    IsSuccess = true,
                    Message = "User created successfully please confirm email",
                };
            }
            else
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                _logger.LogError("Error creating user: {Errors}", errors);
                return new ResponseDto
                {
                    IsSuccess = false,
                    Message = "User creation failed: " + errors,
                };
            }
        }
    }
}
