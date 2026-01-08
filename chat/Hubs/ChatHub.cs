using chat.Data;
using Microsoft.AspNetCore.SignalR;
using chat.Models;

namespace chat.Hubs
{
    public class ChatHub : Hub
    {
        private readonly ChatDbContext _db;

        public ChatHub(ChatDbContext db)
        {
            _db = db;
        }

        public override async Task OnConnectedAsync()
        {
            var connectionId = Context.ConnectionId;

            var user = new ChatUser
            {
                Name = "User" + connectionId.Substring(0, 5),
                ConnectionId = connectionId
            };

            _db.Users.Add(user);
            _db.SaveChanges();

            await Clients.All.SendAsync("UserJoined", user.Name);

            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var connectionId = Context.ConnectionId;

            var user = _db.Users.FirstOrDefault(x => x.ConnectionId == connectionId);
            if (user != null)
            {
                _db.Users.Remove(user);
                _db.SaveChanges();

                await Clients.All.SendAsync("UserLeft", user.Name);
            }

            await base.OnDisconnectedAsync(exception);
        }

        public async Task SendMessage(string user, string message)
        {
            var chatMessage = new ChatMessage
            {
                UserName = user,
                Text = message,
                Time = DateTime.Now
            };

            _db.Messages.Add(chatMessage);
            _db.SaveChanges();

            await Clients.All.SendAsync("ReceiveMessage", user, message, chatMessage.Time.ToString("HH:mm:ss"));
        }
        public async Task GetUsers()
        {
            var users = _db.Users.ToList();
            await Clients.Caller.SendAsync("UsersList", users);
        }
    }
}


