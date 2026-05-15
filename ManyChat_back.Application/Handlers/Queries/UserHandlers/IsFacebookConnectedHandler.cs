using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Application.Queries.UserQueries;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ManyChat_back.Application.Handlers.Queries.UserHandlers
{
    public class IsFacebookConnectedHandler
        : IRequestHandler<IsFacebookConnectedQuery, ResponseDto<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<IsFacebookConnectedHandler> _logger;

        public IsFacebookConnectedHandler(
            IUnitOfWork unitOfWork,
            ILogger<IsFacebookConnectedHandler> logger
        )
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ResponseDto<bool>> Handle(
            IsFacebookConnectedQuery request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var user = await _unitOfWork.Users.GetItemWithExs(
                    e => e.Id == request.UserId,
                    new[] { "MainClient" }
                );

                if (user == null)
                {
                    _logger.LogWarning("User with ID {UserId} not found", request.UserId);
                    return new ResponseDto<bool>
                    {
                        Message = "User not found",
                        IsSuccess = false,
                        StatusCode = 404,
                        Data = false,
                    };
                }

                // Check if user has MainClient and Facebook access token
                bool isFacebookConnected =
                    user.MainClient != null
                    && !string.IsNullOrEmpty(user.MainClient.FacebookAccessToken)
                    && (
                        user.MainClient.FacebookAccessTokenExpiredAt == null
                        || user.MainClient.FacebookAccessTokenExpiredAt > DateTime.UtcNow
                    );

                return new ResponseDto<bool>
                {
                    Message = isFacebookConnected
                        ? "User is connected to Facebook"
                        : "User is not connected to Facebook",
                    IsSuccess = true,
                    StatusCode = 200,
                    Data = isFacebookConnected,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error checking Facebook connection for user {UserId}",
                    request.UserId
                );
                return new ResponseDto<bool>
                {
                    Message = "An error occurred while checking Facebook connection",
                    IsSuccess = false,
                    StatusCode = 500,
                    Data = false,
                };
            }
        }
    }
}
