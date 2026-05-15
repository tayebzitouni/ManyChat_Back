using System;

namespace ManyChat_back.Application.DTOS.FacebookPageDtos
{
    public class FacebookPageCreateDto
    {
        public string PageId { get; set; } = null!;
        public string PageName { get; set; } = null!;
        public string AccessToken { get; set; } = null!;
        public string UserId { get; set; } = null!;
    }
}
