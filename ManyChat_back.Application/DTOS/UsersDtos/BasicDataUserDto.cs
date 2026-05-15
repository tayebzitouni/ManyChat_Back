using static ManyChat_back.Core.Types.AllEnums;

namespace ManyChat_back.Application.DTOS.UsersDtos
{
    public class BasicDataUserDto
    {
        public string? Email { get; set; }
        public string? FullName { get; set; }
        public string? PhoneNumber { get; set; }
        public TypeUser UserType { get; set; } = TypeUser.NormalUser;
    }
}
