using ManyChat_back.Application.Commands.PostsCommandes;
using ManyChat_back.Application.Common.Interfaces;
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
    public class DeletePostCommandHandler : IRequestHandler<DeletePostCommand, ResponseDto<bool>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeletePostCommandHandler> _logger;
        private readonly HttpClient _httpClient;

        public DeletePostCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<DeletePostCommandHandler> logger,
            HttpClient httpClient)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _httpClient = httpClient;
        }

        public async Task<ResponseDto<bool>> Handle(DeletePostCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var post = await _unitOfWork.Posts.GetItemWithExs(f=>f.Id==request.Id);
                if (post == null)
                    return new ResponseDto<bool> { IsSuccess = false, StatusCode = 404, Message = "Post not found" };

                // Delete from Facebook if published
                if (!string.IsNullOrEmpty(post.FacebookPostId) && !string.IsNullOrEmpty(request.PageAccessToken))
                {
                    var url = $"https://graph.facebook.com/v21.0/{post.FacebookPostId}?access_token={request.PageAccessToken}";
                    var fbResponse = await _httpClient.DeleteAsync(url);
                    var fbContent = await fbResponse.Content.ReadAsStringAsync();

                    if (!fbResponse.IsSuccessStatusCode)
                        _logger.LogWarning("Failed to delete Facebook post: {Error}", fbContent);
                    else
                        _logger.LogInformation("Facebook post deleted: {Id}", post.FacebookPostId);
                }

                _unitOfWork.Posts.DeleteItem(post);
                await _unitOfWork.SaveChangesAsync();

                return new ResponseDto<bool>
                {
                    IsSuccess = true,
                    StatusCode = 200,
                    Message = "Post deleted successfully",
                    Data = true
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting post");
                return new ResponseDto<bool>
                {
                    IsSuccess = false,
                    StatusCode = 500,
                    Message = "Internal server error",
                    Data = false
                };
            }
        }
    }
}
