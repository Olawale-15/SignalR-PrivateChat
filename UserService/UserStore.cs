using OneToOneChat.Model;
using System.Collections.Concurrent;

namespace OneToOneChat.UserService
{
    public class UserStore
    {
        private static ConcurrentDictionary<string, User> _users = new();

        public User CreateUser(string username, string email, string passwordHash)
        {
            var user = new User
            {
                Username = username,
                Email = email,
                PasswordHash = passwordHash
            };

            _users[email] = user;

            return user;
        }

        public User GetByEmail(string email)
        {
            _users.TryGetValue(email, out var user);
            return user;
        }

        public User GetById(string id)
        {
            return _users.Values.FirstOrDefault(x => x.Id == id);
        }
    }
}
