
using ManyChat_back.Application.DTOS.SharedDtos;
using MediatR;

namespace ManyChat_back.Application.Commands.AuthCommands
{
    public class FacebookCallbackCommand : IRequest<ResponseDto<AuthModel>>
    {
        public FacebookCallbackCommand(string? email, string? accessToken, string? facebookId, string? name)
        {
            Email = email;
            AccessToken = accessToken;
            FacebookId = facebookId;
            Name = name;
        }

        public string AccessToken { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string FacebookId { get; set; } = null!;
    }
}
