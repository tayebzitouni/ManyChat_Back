using System;

namespace ManyChat_back.Application.DTOS.BroadcastDtos
{
    public class BroadcastCreateDto
    {
        public string Title { get; set; } = null!;
        public string MessageContent { get; set; } = null!;
        public DateTime ScheduledAt { get; set; }
        public int PageId { get; set; }
    }
}
