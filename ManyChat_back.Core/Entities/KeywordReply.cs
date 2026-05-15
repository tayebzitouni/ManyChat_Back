namespace ManyChat_back.Core.Entities
{
    public class KeywordReply
    {
        public int Id { get; set; }
        public string Keyword { get; set; } = null!;
        public string ReplyText { get; set; } = null!;

        public int PageId { get; set; }
        public FacebookPage Page { get; set; }
    }
}
