using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Core.Entities;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.InfraStructre.Services.FaceBookService
{
    public class FacebookPublicService : IFacebookPublicService
    {
        private readonly HttpClient _http;

        public FacebookPublicService(HttpClient http)
        {
            _http = http;
        }

        public async Task<string?> CreatePostOnFacebookAsync(string pageId, string pageAccessToken, string message, string? link = null)
        {
            var url = $"https://graph.facebook.com/v24.0/posts?access_token={pageAccessToken}";
            var payload = new Dictionary<string, string> { { "message", message } };
            if (!string.IsNullOrWhiteSpace(link)) payload["link"] = link!;
            var response = await _http.PostAsync(url, new FormUrlEncodedContent(payload));
            var body = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode) return null;
            dynamic json = JsonConvert.DeserializeObject(body)!;
           
            return json.id;
        }

        public async Task<bool> DeletePostOnFacebookAsync(string postId, string pageAccessToken)
        {
            var url = $"https://graph.facebook.com/v21.0/me/feed?access_token={{userAccessToken}}\r\n";
            var response = await _http.DeleteAsync(url);
            var body = await response.Content.ReadAsStringAsync();
            return response.IsSuccessStatusCode;
        }

        public async Task<IEnumerable<ManyChat_back.Application.DTOS.PostsDtos.PostGetDto>> GetPostsFromFacebookAsync(int pageId, string pageAccessToken)
        {
            var url = $"https://graph.facebook.com/v24.0/{pageId}/posts?access_token={pageAccessToken}";
            var response = await _http.GetStringAsync(url);
            dynamic json = JsonConvert.DeserializeObject(response)!;
            var list = new List<ManyChat_back.Application.DTOS.PostsDtos.PostGetDto>();
            foreach (var it in json.data)
            {
                list.Add(new ManyChat_back.Application.DTOS.PostsDtos.PostGetDto
                {
                    Id = Guid.NewGuid(), // local unique ID
                    Title = it.message != null && it.message.Length > 50 ? it.message.Substring(0, 50) + "..." : "Facebook Post",
                    Body = it.message ?? string.Empty,
                    CreatedAt = DateTime.TryParse(it.created_time, out DateTime parsed)
         ? parsed
         : DateTime.UtcNow,
                    Status = "published",
                    
                 
                });

            }
            return list;
        }
    }

  
}
