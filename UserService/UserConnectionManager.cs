
using Microsoft.AspNetCore.Authorization;
using System.Collections.Concurrent;

namespace OneToOneChat.UserService
{
    [Authorize]
    public class UserConnectionManager : IUserConnectionManager
    {

        // Dictionary to store userId -> connectionId
        private static ConcurrentDictionary<string, string> _userConnections = new();

        // Dictionary to store connectionId -> userId (for reverse lookup)
        private static ConcurrentDictionary<string, string> _connectionUsers = new();
        public void AddConnection(string userId, string connectionId)
        {
            _userConnections.AddOrUpdate(userId, connectionId, (key, oldValue) => connectionId);
            _connectionUsers.AddOrUpdate(connectionId, userId, (key, oldValue) => userId);
        }

        public string GetConnectionId(string userId)
        {
            _userConnections.TryGetValue(userId, out string connectionId);
            return connectionId;
        }

        public List<string> GetOnlineUsers()
        {
            return _userConnections.Keys.ToList();
        }

        public void RemoveConnection(string connectionId)
        {
            if (_connectionUsers.TryRemove(connectionId, out string userId))
            {
                _userConnections.TryRemove(userId, out _);
            }
        }


    }
}
