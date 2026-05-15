using System;

namespace ManyChat_back.Application.DTOS.MessageDtos
{
    public class MessageGetDto
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public bool IsFromPage { get; set; }
        public DateTime SentAt { get; set; }
        public int PageId { get; set; }
        public int? SubscriberId { get; set; }
    }
}
