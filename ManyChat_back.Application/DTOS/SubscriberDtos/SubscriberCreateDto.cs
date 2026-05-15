using System;

namespace ManyChat_back.Application.DTOS.SubscriberDtos
{
    public class SubscriberCreateDto
    {
        public string FacebookUserId { get; set; } = null!;
        public string Name { get; set; } = null!;
        public string ProfilePicUrl { get; set; }
        public int PageId { get; set; }
    }
}
