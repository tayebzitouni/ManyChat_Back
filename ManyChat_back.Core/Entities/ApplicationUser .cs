using Microsoft.AspNetCore.Identity;
using static ManyChat_back.Core.Types.AllEnums;

namespace ManyChat_back.Core.Entities
{
    public class ApplicationUser : IdentityUser
    {
        public string FullName { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public bool IsDeleted { get; set; } = false;
        public DateTime LastActiveDate { get; set; } = DateTime.UtcNow;
        public DateTime? LastConfirmationEmailDate { get; set; } = null;
        public int ConfirmationEmailsSentToday { get; set; } = 0;

        public string PhoneNumber { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public TypeUser TypeUser { get; set; } = TypeUser.NormalUser;
        public bool IsActive { get; set; } = true;
        public RefreshToken? RefreshToken { get; set; }

       
        public MainClient? MainClient { get; set; }
    }
}
