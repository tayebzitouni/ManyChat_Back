using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ManyChat_back.Application.Commands.AuthCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.Common.IRepositories;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ManyChat_back.Application.Handlers.Commands.AuthHandlers
{
    public class FacebookCallbackHandler
        : IRequestHandler<FacebookCallbackCommand, ResponseDto<AuthModel>>
    {
        private readonly ILogger<FacebookCallbackHandler> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IAuthRepository _authRepository;
        private readonly IFaceBookService _faceBookService;

        public FacebookCallbackHandler(
            ILogger<FacebookCallbackHandler> logger,
            IUnitOfWork unitOfWork,
            IAuthRepository authRepository,
            IFaceBookService faceBookService
        )
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _authRepository = authRepository;
            _faceBookService = faceBookService;
        }

        public async Task<ResponseDto<AuthModel>> Handle(
            FacebookCallbackCommand request,
            CancellationToken cancellationToken
        )
        {
            _logger.LogInformation("Facebook callback received for email: {Email}", request.Email);
            var user = await _unitOfWork.Users.GetItemWithExs(e => e.Email == request.Email,["MainClient"]);

            if (user == null || user.MainClient == null)
            {
                _logger.LogWarning("User with email {Email} not found", request.Email);
                return new ResponseDto<AuthModel>
                {
                    IsSuccess = false,
                    Message = "User not found",
                    StatusCode = 404,
                };
            }
            //  get log token from facebook

            _logger.LogInformation("Getting log token from Facebook {AccessToken}", request.AccessToken);
            var logToken = await _faceBookService.GetLogTokenFromFacebook(request.AccessToken);
            if (string.IsNullOrEmpty(logToken))
            {
                _logger.LogWarning("Error getting log token from Facebook");
                return new ResponseDto<AuthModel>
                {
                    IsSuccess = false,
                    Message = "Error getting log token from Facebook",
                    StatusCode = 400,
                };
            }

            // 
            // update user with log token
            user.MainClient.FaceBookLongAccessToken = request.AccessToken;
            user.MainClient.FacebookAccessToken = logToken;
            user.MainClient.FacebookAccessTokenExpiredAt = DateTime.UtcNow.AddHours(2);
            var result = _unitOfWork.Users.UpdateItem(user);

            if (!result.IsSuccess)
            {
                _logger.LogWarning("Error updating user");
                return new ResponseDto<AuthModel>
                {
                    IsSuccess = false,
                    Message = "Error updating user",
                    StatusCode = 400,
                };
            }

            await _unitOfWork.SaveChangesAsync();

            var authModel = await _authRepository.LoginAsyncWithFacebook(user);
            if (!authModel.IsSuccess)
            {
                _logger.LogWarning("Error logging in with Facebook");
                return new ResponseDto<AuthModel>
                {
                    IsSuccess = false,
                    Message = "Error logging in with Facebook",
                    StatusCode = 400,
                };
            }

            return new ResponseDto<AuthModel>
            {
                IsSuccess = true,
                Message = "Login with Facebook successful",
                Data = authModel,
                StatusCode = 200,
            };
        }
    }
}
