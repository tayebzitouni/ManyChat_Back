using System;

namespace ManyChat_back.Application.DTOS.KeywordReplyDtos
{
    public class KeywordReplyCreateDto
    {
        public string Keyword { get; set; } = null!;
        public string ReplyText { get; set; } = null!;
        public int PageId { get; set; }
    }
}
