using System;

namespace ManyChat_back.Application.DTOS.KeywordReplyDtos
{
    public class KeywordReplyGetDto
    {
        public int Id { get; set; }
        public string Keyword { get; set; }
        public string ReplyText { get; set; }
        public int PageId { get; set; }
    }
}
