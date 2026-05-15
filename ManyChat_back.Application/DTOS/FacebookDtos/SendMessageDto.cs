namespace ManyChat_back.Application.DTOS.FacebookDtos
{
    public class SendMessageDto
    {
        public string Recipient { get; set; } = null!;
        public string Messaging_type { get; set; } = null!;
        public string Message { get; set; } = null!;
        public string PAGE_ID { get; set; } = null!;
        public List<ButtonDto>? Buttons { get; set; }

    }

    public class SendMessageResponseDto
    {
        public string Recipient_id { get; set; } = null!;
        public string Message_id { get; set; } = null!;
    }

    public class ButtonDto
    {
        public string Type { get; set; } = null!;    // e.g., "postback"
        public string Title { get; set; } = null!;   // Button text
        public string Payload { get; set; } = null!; // The payload your webhook will receive
    }

}
