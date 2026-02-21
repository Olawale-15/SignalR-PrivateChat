using Microsoft.AspNetCore.SignalR;
using OneToOneChat.Model;
using OneToOneChat.UserService;
using System.Security.Claims;

namespace OneToOneChat.MessageHub
{
    public class ChatHub : Hub
    {
        private readonly IUserConnectionManager _userConnectionManager;
        private readonly static Dictionary<string, List<PrivateMessageModel>> _messageHistory = new();

        public ChatHub(IUserConnectionManager userConnectionManager)
        {
            _userConnectionManager = userConnectionManager;
        }

        // Get current user ID from claims
        private string GetCurrentUserId()
        {
            return Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

        private string GetCurrentUserName()
        {
            return Context.User?.FindFirst(ClaimTypes.Name)?.Value ?? "Unknown";
        }

        public override async Task OnConnectedAsync()
        {
            var userId = GetCurrentUserId();
            if (!string.IsNullOrEmpty(userId))
            {
                _userConnectionManager.AddConnection(userId, Context.ConnectionId);

                // Notify all online users that this user is online
                await Clients.All.SendAsync("UserOnline", userId);

                // Send list of online users to the newly connected user
                var onlineUsers = _userConnectionManager.GetOnlineUsers();
                await Clients.Caller.SendAsync("OnlineUsers", onlineUsers);

                // Send unread messages if any
                await SendUnreadMessages(userId);
            }

            await base.OnConnectedAsync();
        }

        // Send private message
        public async Task SendPrivateMessage(SendMessageDto message)
        {
            var senderId = GetCurrentUserId();
            var senderName = GetCurrentUserName();

            if (string.IsNullOrEmpty(senderId)) return;

            var privateMessage = new PrivateMessageModel
            {
                SenderId = senderId,
                SenderName = senderName,
                ReceiverId = message.ReceiverId,
                Content = message.Content,
                Timestamp = DateTime.UtcNow,
                IsRead = false,
                Type = message.Type
            };

            // Store message in history
            StoreMessage(privateMessage);

            // Create DTO for client
            var messageDto = new MessageDto
            {
                Id = privateMessage.Id,
                SenderId = senderId,
                SenderName = senderName,
                Content = message.Content,
                Timestamp = privateMessage.Timestamp,
                IsRead = false,
                IsMine = false,
                Type = message.Type
            };

            // Send to receiver if online
            var receiverConnectionId = _userConnectionManager.GetConnectionId(message.ReceiverId);
            if (!string.IsNullOrEmpty(receiverConnectionId))
            {
                // Send to receiver
                await Clients.Client(receiverConnectionId).SendAsync("ReceivePrivateMessage", messageDto);

                // Send delivery receipt to sender
                await Clients.Caller.SendAsync("MessageDelivered", message.ReceiverId);
            }
            else
            {
                // Store as offline message
                await Clients.Caller.SendAsync("UserOffline", message.ReceiverId);
            }

            // Send confirmation to sender with message marked 
            messageDto.IsMine = true;
            await Clients.Caller.SendAsync("MessageSent", messageDto);
        }

        // Mark message as read
        public async Task MarkMessageAsRead(string senderId)
        {
            var currentUserId = GetCurrentUserId();

            // Update messages in history
            if (_messageHistory.ContainsKey(GetChatKey(senderId, currentUserId)))
            {
                var messages = _messageHistory[GetChatKey(senderId, currentUserId)];
                foreach (var msg in messages.Where(m => m.SenderId == senderId && !m.IsRead))
                {
                    msg.IsRead = true;
                }
            }

            // Notify sender that messages were read
            var senderConnectionId = _userConnectionManager.GetConnectionId(senderId);
            if (!string.IsNullOrEmpty(senderConnectionId))
            {
                await Clients.Client(senderConnectionId).SendAsync("MessagesRead", currentUserId);
            }
        }

        // Typing indicator
        public async Task SendTypingIndicator(TypingIndicatorDto typingIndicator)
        {
            var senderId = GetCurrentUserId();
            var receiverConnectionId = _userConnectionManager.GetConnectionId(typingIndicator.ReceiverId);

            if (!string.IsNullOrEmpty(receiverConnectionId))
            {
                await Clients.Client(receiverConnectionId).SendAsync("UserTyping", new
                {
                    UserId = senderId,
                    IsTyping = typingIndicator.IsTyping
                });
            }
        }

        // Get chat history with specific user
        public async Task GetChatHistory(string withUserId)
        {
            var currentUserId = GetCurrentUserId();
            var chatKey = GetChatKey(currentUserId, withUserId);

            if (_messageHistory.ContainsKey(chatKey))
            {
                var messages = _messageHistory[chatKey]
                    .OrderBy(m => m.Timestamp)
                    .Select(m => new MessageDto
                    {
                        Id = m.Id,
                        SenderId = m.SenderId,
                        SenderName = m.SenderName,
                        Content = m.Content,
                        Timestamp = m.Timestamp,
                        IsRead = m.IsRead,
                        IsMine = m.SenderId == currentUserId,
                        Type = m.Type
                    })
                    .ToList();

                await Clients.Caller.SendAsync("ChatHistory", withUserId, messages);
            }
        }


        // Helper methods
        private void StoreMessage(PrivateMessageModel message)
        {
            var chatKey = GetChatKey(message.SenderId, message.ReceiverId);

            if (!_messageHistory.ContainsKey(chatKey))
            {
                _messageHistory[chatKey] = new List<PrivateMessageModel>();
            }

            message.Id = _messageHistory[chatKey].Count + 1;
            _messageHistory[chatKey].Add(message);
        }

        private string GetChatKey(string userId1, string userId2)
        {
            // Sort IDs to ensure consistent key regardless of order
            var ids = new[] { userId1, userId2 }.OrderBy(id => id).ToArray();
            return $"{ids[0]}_{ids[1]}";
        }


        private async Task SendUnreadMessages(string userId)
        {
            // Find all unread messages for this user
            foreach (var chat in _messageHistory)
            {
                var unreadMessages = chat.Value
                    .Where(m => m.ReceiverId == userId && !m.IsRead)
                    .ToList();

                if (unreadMessages.Any())
                {
                    foreach (var msg in unreadMessages)
                    {
                        var messageDto = new MessageDto
                        {
                            Id = msg.Id,
                            SenderId = msg.SenderId,
                            SenderName = msg.SenderName,
                            Content = msg.Content,
                            Timestamp = msg.Timestamp,
                            IsRead = false,
                            IsMine = false,
                            Type = msg.Type
                        };

                        await Clients.Caller.SendAsync("ReceivePrivateMessage", messageDto);
                    }
                }
            }

        }
    }
}
