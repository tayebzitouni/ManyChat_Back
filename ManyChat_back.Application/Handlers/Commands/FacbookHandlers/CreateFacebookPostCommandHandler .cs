using AutoMapper;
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
using Newtonsoft.Json;
using ManyChat_back.Application.Commands.PostsCommandes;

namespace ManyChat_back.Application.Handlers.Commands.FacbookHandlers
{
    public class CreateFacebookPostCommandHandler : IRequestHandler<CreateFacebookPostCommand, ResponseDto<PostGetDto>>
    {
        private readonly HttpClient _httpClient;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateFacebookPostCommandHandler> _logger;

        public CreateFacebookPostCommandHandler(
            HttpClient httpClient,
            IMapper mapper,
            IUnitOfWork unitOfWork,
            ILogger<CreateFacebookPostCommandHandler> logger)
        {
            _httpClient = httpClient;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ResponseDto<PostGetDto>> Handle(CreateFacebookPostCommand request, CancellationToken cancellationToken)
        {
            try
            {
                var url = $"https://graph.facebook.com/v21.0/me/feed?access_token={request.PageAccessToken}";

                var payload = new Dictionary<string, string>
                {
                    { "message", request.Message }
                };

                if (!string.IsNullOrEmpty(request.Link))
                    payload["link"] = request.Link;

                var response = await _httpClient.PostAsync(url, new FormUrlEncodedContent(payload));
                var content = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Facebook post failed: {Response}", content);
                    return new ResponseDto<PostGetDto>
                    {
                        IsSuccess = false,
                        StatusCode = (int)response.StatusCode,
                        Message = $"Facebook API error: {content}"
                    };
                }

                var fbResponse = JsonConvert.DeserializeObject<FacebookPostResponse>(content);

                // Save post in DB
                var post = new Core.Entities.Post
                {
                    Title = request.Message.Length > 50 ? request.Message.Substring(0, 50) + "..." : request.Message,
                    Body = request.Message,
                    Status = "published",
                   
                    CreatedAt = DateTime.UtcNow
                };

                await _unitOfWork.Posts.CreateItemAsync(post);
                await _unitOfWork.SaveChangesAsync();

                var dto = _mapper.Map<PostGetDto>(post);
                dto.Id = post.Id;

                return new ResponseDto<PostGetDto>
                {
                    IsSuccess = true,
                    StatusCode = 200,
                    Message = "Post successfully created on Facebook and saved locally",
                    Data = dto
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating Facebook post");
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
