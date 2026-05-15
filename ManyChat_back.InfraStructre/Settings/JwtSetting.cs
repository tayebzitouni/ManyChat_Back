namespace ManyChat_back.InfraStructre.Settings
{
    public class JwtSetting
    {
        public string Key { get; set; } = null!;
        public string Issuer { get; set; } = null!;
        public string Audience { get; set; } = null!;
        public int AccessTokenExpiredOnMinutes { get; set; }
        public int RefreshTokenExpiredOnHours { get; set; }
        public int CodeExpiration { get; set; }
        public string CodeKeyIncryptor { get; set; } = null!;
    }
}
