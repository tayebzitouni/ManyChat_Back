using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManyChat_back.Core.Entities
{
    public class Subscriber
    {
        public int Id { get; set; }
        public string FacebookUserId { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string ProfilePicUrl { get; set; }
        public DateTime SubscribedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;

        public bool NotificationEnabled { get; set; } = false; // هل المستخدم فعّل الإشعارات
        public DateTime? LastInteractionAt { get; set; } // آخر مرة تفاعل فيها

        public int PageId { get; set; }
        public FacebookPage Page { get; set; }
    }
}
