
using System.ComponentModel.DataAnnotations;
using static ManyChat_back.Core.Types.AllEnums;

namespace ManyChat_back.Core.Entities
{
    public class Message
    {

        [Key]
        public int Id { get; set; }

        // public string SenderId { get; set; } = null!;
        public string ReceiverId { get; set; } = null!;
        public string Content { get; set; } = null!;
        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        //send or receive
        public MessageDirection MessageDirection { get; set; } = MessageDirection.Receive;

        // For page (always required)
        public int PageId { get; set; }
        public FacebookPage Page { get; set; }

        // If message is from subscriber
        public int? SubscriberId { get; set; }
        public Subscriber? Subscriber { get; set; }

        // If message is sent BY our user (like agent logged in dashboard)
        public string? SenderId { get; set; }
        public ApplicationUser? Sender { get; set; }
    }
}
