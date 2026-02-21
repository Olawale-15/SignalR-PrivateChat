namespace OneToOneChat.Model
{
    public class PrivateMessageModel
    {
        public int Id { get; set; }
        public string SenderId { get; set; }
        public string SenderName { get; set; }
        public string ReceiverId { get; set; }
        public string Content { get; set; }
        public DateTime Timestamp { get; set; }
        public bool IsRead { get; set; }
        public MessageType Type { get; set; }
    }


    public enum MessageType
    {
        Text,
        Image,
        File
    }

    public class SendMessageDto
    {
        public string ReceiverId { get; set; }
        public string Content { get; set; }
        public MessageType Type { get; set; } = MessageType.Text;
    }

    public class MessageDto
    {
        public int Id { get; set; }
        public string SenderId { get; set; }
        public string SenderName { get; set; }
        public string Content { get; set; }
        public DateTime Timestamp { get; set; }
        public bool IsRead { get; set; }
        public bool IsMine { get; set; }
        public MessageType Type { get; set; }
    }

    public class TypingIndicatorDto
    {
        public string ReceiverId { get; set; }
        public bool IsTyping { get; set; }
    }

    public class UserDto
    {
        public string Id { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public bool IsOnline { get; set; }
        public DateTime? LastSeen { get; set; }
    }
}
