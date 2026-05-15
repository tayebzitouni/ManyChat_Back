using System;

namespace ManyChat_back.Application.DTOS.KeywordReplyDtos
{
    public class KeywordReplyUpdateDto
    {
        public string Keyword { get; set; } = null!;
        public string ReplyText { get; set; } = null!;
    }
}
