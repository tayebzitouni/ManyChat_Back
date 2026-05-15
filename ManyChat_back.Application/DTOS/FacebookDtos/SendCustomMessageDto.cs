namespace ManyChat_back.Application.DTOS.FacebookDtos
{
    public class SendCustomMessageDto
    {
        public string RecipientId { get; set; } = null!;
        public string Message { get; set; } = null!;
        public string PageId { get; set; } = null!;
        public string? SenderId { get; set; } // User ID who sent the message from dashboard
    }
}
