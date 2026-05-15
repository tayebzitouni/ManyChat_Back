using ManyChat_back.Application.DTOS.FacebookDtos;
using ManyChat_back.Application.DTOS.SharedDtos.FaceBookDtos;

namespace ManyChat_back.Application.Common.Interfaces
{
    public interface IFaceBookService
    {
        Task<string> GetLogTokenFromFacebook(string accessToken);
        Task<FacebookPagesResponseDto> GetFacebookPages(string accessToken);

        Task<bool> SubscribeFacebookPageToUser(string pageAccessToken, string pageId);

        // greeting text dto
        Task<bool> SetupGreetingText(
            string pageAccessToken,
            string pageId,
            SetupGreetingTextDto greetingTextDto
        );
        Task<bool> SetupButton(
            string pageAccessToken,
            string pageId,
            SetupButtonDto setupButtonDto
        );
        Task<bool> SetupPersistentMenu(
            string pageAccessToken,
            string pageId,
            SetupPersistentMenuDto setupPersistentMenuDto
        );

        Task<SubscriberResponseDto> GetSubscriber(string pageAccessToken, string subscriberId);

        // private async Task<SendMessageResponseDto> SendMessage(
        //     string recipient,
        //     string messaging_type,
        //     string message,
        //     string PAGE_ID
        // )
        // {
        //     var request = new HttpRequestMessage(
        //         HttpMethod.Post,
        //         string.Format(url_messages, PAGE_ID)
        //     );
        //     var messageData = new
        //     {
        //         recipient = new { id = recipient },
        //         messaging_type = messaging_type,
        //         message = new { text = message },
        //     };
        //     request.Content = JsonContent.Create(messageData);
        //     var response = await _httpClient.SendAsync(request);
        //     var responseBody = await response.Content.ReadAsStringAsync();
        //     var res = JsonConvert.DeserializeObject<SendMessageResponseDto>(responseBody);
        //     return res;
        // }

        Task<SendMessageResponseDto> SendMessageAsync(SendMessageDto sendMessageDto);
    }
}
