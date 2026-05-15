using System.Text.Json.Serialization;

namespace ManyChat_back.Application.DTOS.FacebookDtos
{
    public class FacebookWebhookDto
    {
        [JsonPropertyName("object")]
        public string Object { get; set; } = null!;
        
        [JsonPropertyName("entry")]
        public List<FacebookWebhookEntry> Entry { get; set; } = new();
    }

    public class FacebookWebhookEntry
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = null!;
        
        [JsonPropertyName("time")]
        public long Time { get; set; }
        
        [JsonPropertyName("messaging")]
        public List<FacebookWebhookMessaging> Messaging { get; set; } = new();
    }

    public class FacebookWebhookMessaging
    {
        [JsonPropertyName("sender")]
        public FacebookWebhookParticipant Sender { get; set; } = null!;
        
        [JsonPropertyName("recipient")]
        public FacebookWebhookParticipant Recipient { get; set; } = null!;
        
        [JsonPropertyName("timestamp")]
        public long Timestamp { get; set; }
        
        [JsonPropertyName("message")]
        public FacebookWebhookMessage? Message { get; set; }
        
        [JsonPropertyName("postback")]
        public FacebookWebhookPostback? Postback { get; set; }
    }

    public class FacebookWebhookParticipant
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = null!;
    }

    public class FacebookWebhookMessage
    {
        [JsonPropertyName("mid")]
        public string Mid { get; set; } = null!;
        
        [JsonPropertyName("text")]
        public string? Text { get; set; }
        
        [JsonPropertyName("quick_reply")]
        public FacebookWebhookQuickReply? QuickReply { get; set; }
        
        [JsonPropertyName("attachments")]
        public List<FacebookWebhookAttachment>? Attachments { get; set; }
    }

    public class FacebookWebhookQuickReply
    {
        [JsonPropertyName("payload")]
        public string Payload { get; set; } = null!;
    }

    public class FacebookWebhookPostback
    {
        [JsonPropertyName("title")]
        public string Title { get; set; } = null!;
        
        [JsonPropertyName("payload")]
        public string Payload { get; set; } = null!;
    }

    public class FacebookWebhookAttachment
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = null!;
        
        [JsonPropertyName("payload")]
        public FacebookWebhookAttachmentPayload Payload { get; set; } = null!;
    }

    public class FacebookWebhookAttachmentPayload
    {
        [JsonPropertyName("url")]
        public string? Url { get; set; }
    }
}
