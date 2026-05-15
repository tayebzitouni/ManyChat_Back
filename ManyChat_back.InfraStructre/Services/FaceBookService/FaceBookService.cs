using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using ManyChat_back.Application.Common.Interfaces;
using ManyChat_back.Application.DTOS.FacebookDtos;
using ManyChat_back.Application.DTOS.SharedDtos.FaceBookDtos;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;

namespace ManyChat_back.InfraStructre.Services.FaceBookService
{
    public class FaceBookService : IFaceBookService
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        private readonly ILogger<FaceBookService> _logger;

        private readonly string UrlBot =
            "https://graph.facebook.com/v24.0/me/messenger_profile?access_token={0}";

        private readonly string UrlMessages =
            "https://graph.facebook.com/v24.0/{0}/messages?access_token={1}";

        public FaceBookService(
            IConfiguration configuration,
            HttpClient httpClient,
            ILogger<FaceBookService> logger
        )
        {
            _configuration = configuration;
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<string> GetLogTokenFromFacebook(string accessToken)
        {
            try
            {
                var url =
                    $"https://graph.facebook.com/oauth/access_token?grant_type=fb_exchange_token&client_id={_configuration["Authentication:Facebook:AppId"]}&client_secret={_configuration["Authentication:Facebook:AppSecret"]}&fb_exchange_token={accessToken}";

                _logger.LogInformation(url);

                var response = await _httpClient.GetAsync(url);
                var result = await response.Content.ReadAsStringAsync();
                var longTokenResponse =
                    System.Text.Json.JsonSerializer.Deserialize<LongTokenResponse>(result);
                return longTokenResponse.AccessToken;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting long token from Facebook", ex.Message);
                return string.Empty;
            }
        }

        public async Task<FacebookPagesResponseDto> GetFacebookPages(string accessToken)
        {
            try
            {
                var url =
                    $"https://graph.facebook.com/v21.0/me/accounts?fields=id,name,category,tasks,is_verified,description,picture,access_token,fan_count&access_token={accessToken}";

                _logger.LogInformation("Getting Facebook pages from URL: {Url}", url);

                var response = await _httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Error getting Facebook pages", response.StatusCode);
                    throw new Exception(response.StatusCode.ToString());
                }
                var result = await response.Content.ReadAsStringAsync();
                _logger.LogInformation("Facebook pages result: {Result}", result);
                var facebookPagesResponse =
                    System.Text.Json.JsonSerializer.Deserialize<FacebookPagesResponseDto>(
                        result,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                    );

                if (facebookPagesResponse == null)
                {
                    _logger.LogError("Error deserializing Facebook pages response is null", result);
                    throw new Exception("Error deserializing Facebook pages - response is null");
                }

                if (facebookPagesResponse.Data == null)
                {
                    _logger.LogError("Facebook pages response Data property is null", result);
                    throw new Exception("Facebook pages response Data property is null");
                }

                _logger.LogInformation(
                    "Facebook pages count: {Count}",
                    facebookPagesResponse.Data.Count
                );

                foreach (var page in facebookPagesResponse.Data)
                {
                    if (page != null)
                    {
                        _logger.LogInformation(
                            "Page ID: {PageId}, Page Name: {PageName}",
                            page.Id ?? "null",
                            page.Name ?? "null"
                        );
                    }
                }

                return facebookPagesResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting Facebook pages: {Message}", ex.Message);
                throw;
            }
        }

        public async Task<bool> SubscribeFacebookPageToUser(string pageAccessToken, string pageId)
        {
            try
            {
                var url =
                    $"https://graph.facebook.com/v21.0/{pageId}/subscribed_apps?subscribed_fields=messages,messaging_postbacks&access_token={pageAccessToken}";

                var response = await _httpClient.PostAsync(url, null);

                var result = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error subscribing Facebook page to user", ex.Message);
                return false;
            }
        }

        public async Task<bool> SetupGreetingText(
            string pageAccessToken,
            string pageId,
            SetupGreetingTextDto greetingTextDto
        )
        {
            try
            {
                var Message = new
                {
                    greeting = new List<GreetingTextSendDto>
                    {
                        new GreetingTextSendDto
                        {
                            Locale = greetingTextDto.Locale,
                            Text = greetingTextDto.Text,
                        },
                    },
                };

                var url = string.Format(UrlBot, pageAccessToken);
                var response = await _httpClient.PostAsync(
                    url,
                    new StringContent(
                        JsonConvert.SerializeObject(Message),
                        Encoding.UTF8,
                        new MediaTypeHeaderValue("application/json")
                    )
                );
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Error setting up greeting text", response.StatusCode);
                    throw new Exception(response.StatusCode.ToString());
                }

                var result = await response.Content.ReadAsStringAsync();

                _logger.LogInformation("Greeting text result: {Result}", result);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting up greeting text", ex.Message);
                return false;
            }
        }
        


        public async Task<bool> SetupButton(
            string pageAccessToken,
            string pageId,
            SetupButtonDto setupButtonDto
        )
        {
            try
            {
                var url = string.Format(UrlBot, pageAccessToken);
                var request = new HttpRequestMessage(HttpMethod.Post, url);
                request.Content = JsonContent.Create(setupButtonDto);
                var response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Error setting up button", response.StatusCode);
                    throw new Exception(response.StatusCode.ToString());
                }
                var result = await response.Content.ReadAsStringAsync();
                _logger.LogInformation("Button result: {Result}", result);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting up button", ex.Message);
                return false;
            }
        }

        public async Task<bool> SetupPersistentMenu(
            string pageAccessToken,
            string pageId,
            SetupPersistentMenuDto setupPersistentMenuDto
        )
        {
            try
            {
                var url = string.Format(UrlBot, pageAccessToken);
                var request = new HttpRequestMessage(HttpMethod.Post, url);
                request.Content = JsonContent.Create(setupPersistentMenuDto);
                var response = await _httpClient.SendAsync(request);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Error setting up persistent menu", response.StatusCode);
                    throw new Exception(response.StatusCode.ToString());
                }
                var result = await response.Content.ReadAsStringAsync();
                _logger.LogInformation("Persistent menu result: {Result}", result);
                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error setting up persistent menu", ex.Message);
                return false;
            }
        }

        public async Task<SubscriberResponseDto> GetSubscriber(
            string pageAccessToken,
            string subscriberId
        )
        {
            try
            {
                var url =
                    $"https://graph.facebook.com/v24.0/{subscriberId}?fields=first_name,last_name,profile_pic&access_token={pageAccessToken}";
                var response = await _httpClient.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                {
                    _logger.LogError("Error getting subscriber", response.StatusCode);
                    throw new Exception(response.StatusCode.ToString());
                }
                var result = await response.Content.ReadAsStringAsync();
                var subscriberResponse = JsonConvert.DeserializeObject<SubscriberResponseDto>(
                    result
                );
                return subscriberResponse;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting subscriber", ex.Message);
                return null;
            }
        }

        //public async Task<SendMessageResponseDto> SendMessageAsync(SendMessageDto sendMessageDto)
        //{
        //    try
        //    {
        //        var request = new HttpRequestMessage(
        //            HttpMethod.Post,
        //            string.Format(UrlMessages, sendMessageDto.PAGE_ID)
        //        );

        //        request.Content = JsonContent.Create(sendMessageDto);
        //        var response = await _httpClient.SendAsync(request);
        //        var responseBody = await response.Content.ReadAsStringAsync();
        //        var res = JsonConvert.DeserializeObject<SendMessageResponseDto>(responseBody);
        //        return res;
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error sending message", ex.Message);
        //        return null;
        //    }
        //}

        public async Task<SendMessageResponseDto> SendMessageAsync(SendMessageDto sendMessageDto)
        {
            try
            {
                var accessToken = _configuration["Facebook:PageAccessToken"];
                var url = $"https://graph.facebook.com/v24.0/{sendMessageDto.PAGE_ID}/messages?access_token={accessToken}";

                var requestBody = new
                {
                    messaging_type = sendMessageDto.Messaging_type,
                    recipient = new { id = sendMessageDto.Recipient },
                    message = new { text = sendMessageDto.Message }
                };

                var response = await _httpClient.PostAsJsonAsync(url, requestBody);
                var responseBody = await response.Content.ReadAsStringAsync();

                var result = JsonConvert.DeserializeObject<SendMessageResponseDto>(responseBody);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending message");
                return null;
            }
        }


        public class GreetingTextSendDto
        {
            public string Locale { get; set; } = null!;
            public string Text { get; set; } = null!;
        }

        public class TokenExpiredException : Exception
        {
            public TokenExpiredException(string message) : base(message) { }
        }
    }
}
