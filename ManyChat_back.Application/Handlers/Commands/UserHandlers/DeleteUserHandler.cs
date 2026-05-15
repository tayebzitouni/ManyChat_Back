using ManyChat_back.Application.Commands.UserCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.Common.IRepositories;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ManyChat_back.Application.Handlers.Commands.UserHandlers
{
    public class DeleteUserHandler : IRequestHandler<DeleteUserCommand, ResponseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthRepository _authRepository;
        private readonly ILogger<DeleteUserHandler> _logger;

        public DeleteUserHandler(
            IUnitOfWork unitOfWork,
            IAuthRepository authRepository,
            ILogger<DeleteUserHandler> logger
        )
        {
            _unitOfWork = unitOfWork;
            _authRepository = authRepository;
            _logger = logger;
        }

        public async Task<ResponseDto> Handle(
            DeleteUserCommand request,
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

            var result = await _authRepository.DeleteUserAsync(request.UserId);

            if (!result.IsSuccess)
            {
                _logger.LogError("Failed to delete user: {Message}", result.Message);
                return new ResponseDto
                {
                    Message = result.Message ?? "Failed to delete user",
                    IsSuccess = false,
                    StatusCode = 400
                };
            }

            return new ResponseDto
            {
                Message = "User deleted successfully",
                IsSuccess = true,
                StatusCode = 200
            };
        }
    }
}
