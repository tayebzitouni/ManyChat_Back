namespace ManyChat_back.Core.Types
{
    public class AllEnums
    {
        //         Response – The message you are sending is a response to a received message. The message can contain promotional and non-promotional content and must be sent during the standard messaging window.

        // Updates – The message you are sending is being sent proactively and is not in response to a received message. The message can contain promotional and non-promotional content and must be sent during the standard messaging window.

        // Tagged Message – The message you are sending is being sent outside the standard messaging window. This message must include a message tag that matches the allowed use case for the tag and contains non-promotional content.

        public enum TypeUser
        {
            Employee = 1,
            NormalUser = 2,
            Admin = 3,
        }

        public enum StatusOperation
        {
            Success = 1,
            Failed = 2,
            NotFound = 3,
            AlreadyExists = 4,
            ValidationError = 5,
        }

        public enum MessageDirection
        {
            Send = 1,
            Receive = 2,
        }

        public enum MessagingType
        {
            Response = 1,
            Updates = 2,
            TaggedMessage = 3,
        }
    }
}
