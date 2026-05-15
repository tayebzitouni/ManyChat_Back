using System;

namespace ManyChat_back.Application.DTOS.MessageDtos
{
    public class MessageCreateDto
    {
        public string SenderId { get; set; } = null!;
        public string ReceiverId { get; set; } = null!;
        public string Content { get; set; } = null!;
        public bool IsFromPage { get; set; }
        public int PageId { get; set; }
        public int? SubscriberId { get; set; }
    }
}
