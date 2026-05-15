using ManyChat_back.Application.Commands.FacebookPageCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ManyChat_back.Application.Handlers.Commands.FacebookPageHandlers
{
    public class SubscribeFacebookPageToUserInAppPotCommandHandler
        : IRequestHandler<SubscribeFacebookPageToUserInAppPotCommand, ResponseDto<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<SubscribeFacebookPageToUserInAppPotCommandHandler> _logger;
        private readonly IFaceBookService _faceBookService;

        public SubscribeFacebookPageToUserInAppPotCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<SubscribeFacebookPageToUserInAppPotCommandHandler> logger,
            IFaceBookService faceBookService
        )
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _faceBookService = faceBookService;
        }

        public async Task<ResponseDto<bool>> Handle(
            SubscribeFacebookPageToUserInAppPotCommand request,
            CancellationToken cancellationToken
        )
        {
            try
            {
                var user = await _unitOfWork.Users.GetItemWithExs(
                    u => u.Id == request.UserId,
                    ["MainClient"]
                );

                if (user == null)
                {
                    return new ResponseDto<bool>
                    {
                        Data = false,
                        Message = "User not found",
                        StatusCode = 404,
                    };
                }

                var page = await _unitOfWork.FacebookPages.GetItemWithExs(p =>
                    p.PageId == request.PageId
                );

                if (page == null)
                {
                    return new ResponseDto<bool>
                    {
                        Data = false,
                        Message = "Page not found",
                        StatusCode = 404,
                    };
                }
                var isSubscribed = await _faceBookService.SubscribeFacebookPageToUser(
                    page.AccessToken,
                    request.PageId
                );
                if (!isSubscribed)
                {
                    return new ResponseDto<bool>
                    {
                        Data = false,
                        Message = "Failed to subscribe Facebook page to user",
                        StatusCode = 500,
                    };
                }
                return new ResponseDto<bool>
                {
                    Data = true,
                    Message = "Facebook page subscribed to user successfully",
                    StatusCode = 200,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error subscribing Facebook page to user", ex.Message);
                return new ResponseDto<bool>
                {
                    Data = false,
                    Message = "Error subscribing Facebook page to user",
                    StatusCode = 500,
                };
            }
        }
    }
}
