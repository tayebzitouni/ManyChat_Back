using System;

namespace ManyChat_back.Application.DTOS.BroadcastDtos
{
    public class BroadcastUpdateDto
    {
        public string Title { get; set; } = null!;
        public string MessageContent { get; set; } = null!;
        public bool IsSent { get; set; }
    }
}
