namespace OneToOneChat.UserService
{
    public interface IUserConnectionManager
    {
        void AddConnection(string userId, string connectionId);
        void RemoveConnection(string connectionId);
        string GetConnectionId(string userId);
        List<string> GetOnlineUsers();
    }
}
