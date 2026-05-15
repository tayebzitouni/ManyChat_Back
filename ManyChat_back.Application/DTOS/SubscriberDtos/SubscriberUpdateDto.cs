using System;

namespace ManyChat_back.Application.DTOS.SubscriberDtos
{
    public class SubscriberUpdateDto
    {
        public string Name { get; set; } = null!;
        public bool IsActive { get; set; }
    }
}
