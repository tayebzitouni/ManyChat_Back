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
    public class UpdateFacebookPagesByAccessTokenHandler
        : IRequestHandler<
            UpdateFacebookPagesByAccessTokenCommand,
            ResponseDto<ICollection<FacebookPageGetDto>>
        >
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdateFacebookPagesByAccessTokenHandler> _logger;
        private readonly IFaceBookService _faceBookService;

        public UpdateFacebookPagesByAccessTokenHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<UpdateFacebookPagesByAccessTokenHandler> logger,
            IFaceBookService faceBookService
        )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _faceBookService = faceBookService;
        }

        public async Task<ResponseDto<ICollection<FacebookPageGetDto>>> Handle(
            UpdateFacebookPagesByAccessTokenCommand request,
            CancellationToken cancellationToken
        )
        {
            try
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

                // Get pages from Facebook API
                var facebookPages = await _faceBookService.GetFacebookPages(
                    user.MainClient.FaceBookLongAccessToken
                );

                if (facebookPages?.Data == null || !facebookPages.Data.Any())
                {
                    _logger.LogWarning("No Facebook pages found for user {UserId}", request.UserId);
                    return new ResponseDto<ICollection<FacebookPageGetDto>>
                    {
                        IsSuccess = false,
                        Message = "No Facebook pages found",
                        StatusCode = 404,
                    };
                }

                var existingPages = await _unitOfWork.FacebookPages.GetItemsWithExs(fp =>
                    fp.MainClientId == user.MainClient.Id
                );

                var facebookPagesEntity = _mapper.Map<ICollection<FacebookPage>>(
                    facebookPages.Data
                );

                foreach (var page in facebookPagesEntity)
                    page.MainClientId = user.MainClient.Id;

                var newPages = facebookPagesEntity
                    .Where(fp => !existingPages.Any(ep => ep.PageId == fp.PageId))
                    .ToList();

                var updatedPages = facebookPagesEntity
                    .Where(fp => existingPages.Any(ep => ep.PageId == fp.PageId))
                    .ToList();

                foreach (var updatedPage in updatedPages)
                {
                    var existing = existingPages.First(ep => ep.PageId == updatedPage.PageId);
                    _mapper.Map(updatedPage, existing); // update existing using AutoMapper
                    existing.UpdatedAt = DateTime.UtcNow;
                }

                if (newPages.Any())
                {
                    var result = await _unitOfWork.FacebookPages.CreateRangeAsync(newPages);
                    if (!result.IsSuccess)
                    {
                        _logger.LogWarning("Error adding new facebook pages to database", request.UserId);
                        return new ResponseDto<ICollection<FacebookPageGetDto>>
                        {
                            IsSuccess = false,
                            Message = "Error adding new facebook pages to database",
                            StatusCode = 400,
                        };
                    }
                }

                await _unitOfWork.SaveChangesAsync();

                var allPages = existingPages.Concat(newPages).DistinctBy(p => p.PageId).ToList();
                var facebookPagesDto = _mapper.Map<ICollection<FacebookPageGetDto>>(allPages);

                return new ResponseDto<ICollection<FacebookPageGetDto>>
                {
                    IsSuccess = true,
                    Message = "Facebook pages synced successfully",
                    Data = facebookPagesDto,
                    StatusCode = 200,
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error updating Facebook pages for user {UserId}",
                    request.UserId
                );
                return new ResponseDto<ICollection<FacebookPageGetDto>>
                {
                    IsSuccess = false,
                    Message = "An error occurred while updating Facebook pages",
                    StatusCode = 500,
                };
            }
        }
    }
}
