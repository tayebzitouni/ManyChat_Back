using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using ManyChat_back.Application.Commands.FacebookPageCommands;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.FacebookPageDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Core.Entities;
using MediatR;
using Microsoft.Extensions.Logging;

namespace ManyChat_back.Application.Handlers.Commands.FacebookPageHandlers
{
    public class GetFacebookPagesByAccessTokenHandler
        : IRequestHandler<
            GetFacebookPagesByAccessTokenCommand,
            ResponseDto<ICollection<FacebookPageGetDto>>
        >
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<GetFacebookPagesByAccessTokenHandler> _logger;
        private readonly IFaceBookService _faceBookService;

        public GetFacebookPagesByAccessTokenHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<GetFacebookPagesByAccessTokenHandler> logger,
            IFaceBookService faceBookService
        )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _faceBookService = faceBookService;
        }

        public async Task<ResponseDto<ICollection<FacebookPageGetDto>>> Handle(
            GetFacebookPagesByAccessTokenCommand request,
            CancellationToken cancellationToken
        )
        {
            var user = await _unitOfWork.Users.GetItemWithExs(
                u => u.Id == request.UserId,
                ["MainClient"]
            );
            if (user == null || user.MainClient == null)
            {
                _logger.LogWarning("User with ID {UserId} not found", request.UserId);
                return new ResponseDto<ICollection<FacebookPageGetDto>>
                {
                    IsSuccess = false,
                    Message = "User not found",
                    StatusCode = 404,
                };
            }

            // check if MainClient has FaceBookLongAccessToken
            if (string.IsNullOrEmpty(user.MainClient.FaceBookLongAccessToken))
            {
                _logger.LogWarning(
                    "MainClient for User ID {UserId} does not have a Facebook long access token",
                    request.UserId
                );
                return new ResponseDto<ICollection<FacebookPageGetDto>>
                {
                    IsSuccess = false,
                    Message = "Facebook long access token not found for main client, please connect facebook account",
                    StatusCode = 404,
                };
            }

            var facebookPages = await _faceBookService.GetFacebookPages(
                user.MainClient.FaceBookLongAccessToken
            );

            if (facebookPages == null || facebookPages.Data == null || !facebookPages.Data.Any())
            {
                _logger.LogWarning("Facebook pages not found", request.UserId);
                return new ResponseDto<ICollection<FacebookPageGetDto>>
                {
                    IsSuccess = false,
                    Message = "Facebook pages not found",
                    StatusCode = 404,
                };
            }
            var facebookPagesEntity = _mapper.Map<ICollection<FacebookPage>>(facebookPages.Data);

            // Set MainClientId and ensure AccessToken is set for each page
            foreach (var page in facebookPagesEntity)
            {
                page.MainClientId = user.MainClient.Id;
                if (string.IsNullOrEmpty(page.AccessToken))
                {
                    var pageFromResponse = facebookPages.Data.FirstOrDefault(p =>
                        p.Id == page.PageId
                    );
                    page.AccessToken =
                        pageFromResponse?.Access_Token
                        ?? throw new Exception($"Access token not found for page {page.PageId}");
                }
            }

            // add facebook pages to database
            var result = await _unitOfWork.FacebookPages.CreateRangeAsync(
                facebookPagesEntity.ToList()
            );
            if (!result.IsSuccess)
            {
                _logger.LogWarning("Error adding facebook pages to database", request.UserId);
                return new ResponseDto<ICollection<FacebookPageGetDto>>
                {
                    IsSuccess = false,
                    Message = "Error adding facebook pages to database",
                    StatusCode = 400,
                };
            }
            await _unitOfWork.SaveChangesAsync();

            return new ResponseDto<ICollection<FacebookPageGetDto>>
            {
                IsSuccess = true,
                Message = "Facebook pages retrieved successfully",
                Data = _mapper.Map<ICollection<FacebookPageGetDto>>(facebookPagesEntity),
                StatusCode = 200,
            };
        }
    }
}
