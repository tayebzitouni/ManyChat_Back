using System;

namespace ManyChat_back.Application.DTOS.BroadcastDtos
{
    public class BroadcastGetDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string MessageContent { get; set; }
        public DateTime ScheduledAt { get; set; }
        public bool IsSent { get; set; }
        public int PageId { get; set; }
    }
}
