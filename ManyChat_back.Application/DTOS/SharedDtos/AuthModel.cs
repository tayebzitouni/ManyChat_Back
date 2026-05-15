using System.Text.Json.Serialization;

namespace ManyChat_back.Application.DTOS.SharedDtos
{
    public class AuthModel
    {
        public string? Message { get; set; }
        public string? FullName { get; set; }
        public bool IsSuccess { get; set; } = false;
        public bool IsAuthenticated { get; set; }
        public string? Username { get; set; }
        public string? Email { get; set; }
        public List<string> Roles { get; set; }
        public string? Token { get; set; }
        public DateTime AcessTokenExpiresOn { get; set; }
        [JsonIgnore(Condition = JsonIgnoreCondition.Always)]
        public string? RefrashToken { get; set; }
        public string? UserId { get; set; }
        public DateTime RefreshTokenExpiresOn { get; set; }
    }
}
