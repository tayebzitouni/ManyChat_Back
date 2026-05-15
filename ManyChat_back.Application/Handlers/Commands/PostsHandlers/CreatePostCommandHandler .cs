using AutoMapper;
using ManyChat_back.Application.Commands.PostsCommandes;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.PostsDtos;
using ManyChat_back.Application.DTOS.SharedDtos;
using ManyChat_back.Core.Entities;
using MediatR;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Application.Handlers.Commands.PostsHandlers
{
    public class CreatePostCommandHandler : IRequestHandler<CreatePostCommand, ResponseDto<PostGetDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly ILogger<CreatePostCommandHandler> _logger;
        private readonly HttpClient _httpClient;
        private readonly IHttpClientFactory _httpClientFactory;

        public CreatePostCommandHandler(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            ILogger<CreatePostCommandHandler> logger,
            IHttpClientFactory httpClientFactory,
            HttpClient httpClient)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _logger = logger;
            _httpClient = httpClient;
            _httpClientFactory = httpClientFactory;
        }

        //public async Task<ResponseDto<PostGetDto>> Handle(CreatePostCommand request, CancellationToken cancellationToken)
        //{
        //    try
        //    {
        //        // Step 1: Create Post locally
        //        var post = _mapper.Map<Core.Entities.Post>(request.Post);
        //        post.CreatedAt = DateTime.UtcNow;
        //        post.Status = "draft";

        //        await _unitOfWork.Posts.CreateItemAsync(post);
        //        await _unitOfWork.SaveChangesAsync();

        //        if (!string.IsNullOrEmpty(request.Post.PageAccessToken))
        //        {
        //            var url = $"https://graph.facebook.com/v24.0/me/feed?access_token={request.Post.PageAccessToken}";


        //            var payload = new Dictionary<string, string>
        //            {
        //                { "message", $"{request.Post.Title}\n\n{request.Post.Body}" }
        //            };

        //            if (!string.IsNullOrEmpty(request.Post.Link))
        //                payload["link"] = request.Post.Link;

        //            var fbResponse = await _httpClient.PostAsync(url, new FormUrlEncodedContent(payload));
        //            var fbContent = await fbResponse.Content.ReadAsStringAsync();

        //            if (!fbResponse.IsSuccessStatusCode)
        //            {
        //                _logger.LogWarning("Facebook API Error: {Error}", fbContent);
        //                post.Status = "local_only";
        //            }
        //            else
        //            {
        //                var fbRes = JsonConvert.DeserializeObject<FacebookPostResponse>(fbContent);
        //                post.Status = "published";
        //                post.FacebookPostId = fbRes.Id;
        //                _logger.LogInformation("Facebook Post Published: {FbPostId}", fbRes.Id);
        //            }

        //            _unitOfWork.Posts.UpdateItem(post);
        //            await _unitOfWork.SaveChangesAsync();
        //        }

        //        var dto = _mapper.Map<PostGetDto>(post);

        //        return new ResponseDto<PostGetDto>
        //        {
        //            IsSuccess = true,
        //            StatusCode = 200,
        //            Message = post.Status == "published"
        //                ? "Post created and published to Facebook"
        //                : "Post created locally",
        //            Data = dto
        //        };
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error creating post");
        //        return new ResponseDto<PostGetDto>
        //        {
        //            IsSuccess = false,
        //            StatusCode = 500,
        //            Message = "Internal server error"
        //        };
        //    }
        //}


        //public async Task<ResponseDto<PostGetDto>> Handle(CreatePostCommand request, CancellationToken cancellationToken)
        //{
        //    try
        //    {
        //        // Map DTO to entity
        //        var post = _mapper.Map<Core.Entities.Post>(request.Post);
        //        post.CreatedAt = DateTime.UtcNow;
        //        post.Status = request.Post.PublishAt.HasValue ? "scheduled" : "draft";

        //        // Fetch Facebook page from database if token not provided
        //        Core.Entities.FacebookPage fbPage = null;

        //        if (!string.IsNullOrEmpty(request.Post.PageAccessToken))
        //        {
        //            // Optionally, handle logic to find page by token if needed
        //            // fbPage = await _unitOfWork.FacebookPages.GetByTokenAsync(request.Post.PageAccessToken);
        //        }
        //        else if (request.Post.FacebookPageId > 0)
        //        {
        //            fbPage = await _unitOfWork.FacebookPages.GetItemWithExs(f => f.PageId == request.Post.FacebookPageId.ToString(), new[] { "posts" } );
        //        }

        //        if (fbPage == null && string.IsNullOrEmpty(request.Post.PageAccessToken))
        //        {
        //            return new ResponseDto<PostGetDto>
        //            {
        //                IsSuccess = false,
        //                StatusCode = 400,
        //                Message = "Invalid Facebook page for this post"
        //            };
        //        }

        //        post.facebookPage = fbPage; // Set the navigation property
        //        post.pagefacebookid = fbPage.Id; // Set the FK explicitly

        //        // Save post locally
        //        await _unitOfWork.Posts.CreateItemAsync(post);
        //        await _unitOfWork.SaveChangesAsync();

        //        // Immediate publish if no schedule
        //        if (!request.Post.PublishAt.HasValue)
        //        {
        //            var client = _httpClientFactory.CreateClient();
        //            var token = request.Post.PageAccessToken ?? fbPage.AccessToken;
        //            var url = $"https://graph.facebook.com/v24.0/me/feed?access_token={token}";

        //            var payload = new Dictionary<string, string>
        //    {
        //        { "message", $"{post.Title}\n\n{post.Body}" }
        //    };

        //            if (!string.IsNullOrEmpty(request.Post.Link))
        //                payload["link"] = request.Post.Link;

        //            var response = await client.PostAsync(url, new FormUrlEncodedContent(payload), cancellationToken);

        //            if (response.IsSuccessStatusCode)
        //            {
        //                post.Status = "published";
        //                post.UpdatedAt = DateTime.UtcNow;
        //            }
        //            else
        //            {
        //                post.Status = "failed";
        //            }

        //            _unitOfWork.Posts.UpdateItem(post);
        //            await _unitOfWork.SaveChangesAsync();
        //        }

        //        var dto = _mapper.Map<PostGetDto>(post);

        //        return new ResponseDto<PostGetDto>
        //        {
        //            IsSuccess = true,
        //            StatusCode = 200,
        //            Message = post.Status == "published"
        //                ? "Post created and published"
        //                : "Post created successfully",
        //            Data = dto
        //        };
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error creating post");
        //        return new ResponseDto<PostGetDto>
        //        {
        //            IsSuccess = false,
        //            StatusCode = 500,
        //            Message = "Internal server error"
        //        };
        //    }
        //}


        public async Task<ResponseDto<PostGetDto>> Handle(CreatePostCommand request, CancellationToken cancellationToken)
        {
            try
            {
                // Map DTO to entity
                var post = _mapper.Map<Core.Entities.Post>(request.Post);
                post.CreatedAt = DateTime.Now;
                post.Status = request.Post.PublishAt.HasValue ? "scheduled" : "draft";

                // Fetch Facebook page from database
                Core.Entities.FacebookPage fbPage = null;

                if (!string.IsNullOrEmpty(request.Post.PageAccessToken))
                {
                    fbPage = await _unitOfWork.FacebookPages
                        .GetItemWithExs(f => f.AccessToken == request.Post.PageAccessToken);
                }

                // Fallback: fetch by FacebookPageId
                if (fbPage == null && request.Post.FacebookPageId > 0)
                {
                    fbPage = await _unitOfWork.FacebookPages
                        .GetItemWithExs(f => f.Id == request.Post.FacebookPageId);
                }

                // If page still null, return error
                if (fbPage == null)
                {
                    return new ResponseDto<PostGetDto>
                    {
                        IsSuccess = false,
                        StatusCode = 400,
                        Message = "Invalid Facebook page for this post"
                    };
                }

                // ✅ Set both FK and navigation property
                post.pagefacebookid = fbPage.Id;
                post.facebookPage = fbPage;

                // Save post locally
                await _unitOfWork.Posts.CreateItemAsync(post);
                await _unitOfWork.SaveChangesAsync();

                // Immediate publish if no schedule
                if (!request.Post.PublishAt.HasValue)
                {
                    var client = _httpClientFactory.CreateClient();
                    var token = request.Post.PageAccessToken ?? fbPage.AccessToken;
                    var url = $"https://graph.facebook.com/v24.0/me/feed?access_token={token}";

                    var payload = new Dictionary<string, string>
            {
                { "message", $"{post.Title}\n\n{post.Body}" }
            };

                    if (!string.IsNullOrEmpty(request.Post.Link))
                        payload["link"] = request.Post.Link;

                    var response = await client.PostAsync(url, new FormUrlEncodedContent(payload), cancellationToken);
                   
                    var fbContent = await response.Content.ReadAsStringAsync();
                    _logger.LogInformation(fbContent);

                    post.Status = response.IsSuccessStatusCode ? "published" : "failed";
                    post.UpdatedAt = DateTime.UtcNow;

                    _unitOfWork.Posts.UpdateItem(post);
                    await _unitOfWork.SaveChangesAsync();
                }

                var dto = _mapper.Map<PostGetDto>(post);

                return new ResponseDto<PostGetDto>
                {
                    IsSuccess = true,
                    StatusCode = 200,
                    Message = post.Status == "published"
                        ? "Post created and published"
                        : "Post created successfully",
                    Data = dto
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating post");
                return new ResponseDto<PostGetDto>
                {
                    IsSuccess = false,
                    StatusCode = 500,
                    Message = "Internal server error"
                };
            }
        }





        private class FacebookPostResponse
        {
            [JsonProperty("id")]
            public string Id { get; set; } = null!;
        }
    }

}
