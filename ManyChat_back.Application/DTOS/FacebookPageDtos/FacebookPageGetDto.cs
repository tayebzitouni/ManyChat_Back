using ManyChat_back.Application.DTOS.BroadcastDtos;
using ManyChat_back.Application.DTOS.KeywordReplyDtos;
using ManyChat_back.Application.DTOS.MessageDtos;
using ManyChat_back.Application.DTOS.SubscriberDtos;

namespace ManyChat_back.Application.DTOS.FacebookPageDtos
{
    public class FacebookPageGetDto
    {
        public int Id { get; set; }
        public string PageId { get; set; } = null!;
        public string PageName { get; set; } = null!;
        public string? Category { get; set; }
        public string? Description { get; set; }
        public string? PictureUrl { get; set; }
        public int? FanCount { get; set; }
        public bool IsVerified { get; set; }
        public bool IsActive { get; set; }
    }
}
