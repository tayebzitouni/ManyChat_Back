namespace ManyChat_back.Core.Entities
{
    public class FacebookPage
    {
        public int Id { get; set; }
        public string PageId { get; set; } = null!;
        public string? PageName { get; set; }
        public string AccessToken { get; set; } = null!;
        public DateTime ConnectedAt { get; set; } = DateTime.UtcNow;

        public string? Category { get; set; }
        public string? Description { get; set; }
        public string? PictureUrl { get; set; }

        //height and width of the picture
        public int? PictureHeight { get; set; } = 0;
        public int? PictureWidth { get; set; } = 0;
        public int? FanCount { get; set; } = 0;
        public List<string> Tasks { get; set; } = new List<string>();
        public bool IsVerified { get; set; } = false;
        public bool IsActive { get; set; } = true;
        public bool IsDeleted { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // relation with main client
        public int MainClientId { get; set; }
        public MainClient MainClient { get; set; } = null!;

        // المجموعات التابعة للصفحة
        public ICollection<Subscriber> Subscribers { get; set; }
        public ICollection<Post> Posts { get; set; }
        public ICollection<Message> Messages { get; set; }
        public ICollection<Broadcast> Broadcasts { get; set; }
        public ICollection<KeywordReply> KeywordReplies { get; set; }
        public ICollection<SetupGreetingText> SetupGreetingTexts { get; set; }
       
    }
}
