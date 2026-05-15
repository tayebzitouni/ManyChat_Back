using System;

namespace ManyChat_back.Application.DTOS.FacebookPageDtos
{
    public class FacebookPageUpdateDto
    {
        public string PageName { get; set; } = null!;
        public string AccessToken { get; set; } = null!;
    }
}
