using AutoMapper;
using ManyChat_back.Application.Commands.PostsCommandes;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.PostsDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Handlers.Commands.PostsHandlers
{
    public class UpdatePostCommandHandler : IRequestHandler<UpdatePostCommand, ResponseDto<PostGetDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<UpdatePostCommandHandler> _logger;
        private readonly HttpClient _httpClient;

        public UpdatePostCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<UpdatePostCommandHandler> logger,
            HttpClient httpClient)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _httpClient = httpClient;
        }

        public async Task<ResponseDto<PostGetDto>> Handle(UpdatePostCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var post = await _unitOfWork.Posts.GetItemWithExs(p => p.Id == request.Post.Id);

                if (post == null)
                {
                    return new ResponseDto<PostGetDto>
                    {
                        IsSuccess = false,
                        StatusCode = 404,
                        Message = "Post not found"
                    };
                }

                post.Title = request.Post.Title;
                post.Body = request.Post.Body;
                post.UpdatedAt = DateTime.UtcNow;

                if (!string.IsNullOrEmpty(post.FacebookPostId))
                {
                    var url = $"https://graph.facebook.com/v21.0/{post.FacebookPostId}?access_token={request.Post.PageAccessToken}";

                    var payload = new Dictionary<string, string>
    {
        { "message", $"{request.Post.Title}\n\n{request.Post.Body}" }
    };

                    var response = await _httpClient.PostAsync(url, new FormUrlEncodedContent(payload));
                    var fbContent = await response.Content.ReadAsStringAsync();

                    if (!response.IsSuccessStatusCode)
                    {
                        _logger.LogWarning("Facebook update failed: {FbError}", fbContent);
                    }
                    else
                    {
                        _logger.LogInformation("Facebook post updated successfully");
                    }
                }


                _unitOfWork.Posts.UpdateItem(post);
                await _unitOfWork.SaveChangesAsync();

                var dto = _mapper.Map<PostGetDto>(post);
                return new ResponseDto<PostGetDto>
                {
                    IsSuccess = true,
                    StatusCode = 200,
                    Message = "Post updated successfully",
                    Data = dto
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating post");
                return new ResponseDto<PostGetDto>
                {
                    IsSuccess = false,
                    StatusCode = 500,
                    Message = "Internal server error"
                };
            }
        }
    }
}
