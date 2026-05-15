using System;
using System.Collections.Generic;
using ManyChat_back.Application.DTOS.MessageDtos;

namespace ManyChat_back.Application.DTOS.SubscriberDtos
{
    public class SubscriberGetDto
    {
        public int Id { get; set; }
        public string FacebookUserId { get; set; }
        public string Name { get; set; }
        public string ProfilePicUrl { get; set; }
        public bool IsActive { get; set; }
        public DateTime SubscribedAt { get; set; }
        public int PageId { get; set; }
        public bool NotificationEnabled { get; set; } = false; // هل المستخدم فعّل الإشعارات
        public DateTime? LastInteractionAt { get; set; } // آخر مرة تفاعل فيها

        public List<MessageGetDto>? Messages { get; set; }
    }
}
