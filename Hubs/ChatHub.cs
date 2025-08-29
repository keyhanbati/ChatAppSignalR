using System.Collections.Concurrent;
using ChatApp.Data;
using ChatApp.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;


[Authorize]

public class ChatHub : Hub
{
    private readonly AppDbContext _db;
    private static ConcurrentDictionary<string, string> _userConnections = new();
    
    public ChatHub(AppDbContext db)
    {
        _db = db;
    }

    public override Task OnConnectedAsync()
    {
        var userId = Context.UserIdentifier;
        if (userId != null)
        {
            _userConnections[userId] = Context.ConnectionId;
        }

        return base.OnConnectedAsync();
    }

    public async Task SendPrivateMessage(string receiverId, string senderName, string message)
    {
        // ذخیره پیام در دیتابیس
        var msg = new Message
        {
            SenderId = Context.UserIdentifier,
            ReceiverId = receiverId,
            Content = message,
            SentAt = DateTime.UtcNow
        };

        _db.Messages.Add(msg);
        await _db.SaveChangesAsync();

        // اگر طرف آنلاین بود، پیام رو براش بفرست
        var connectionId = GetConnectionId(receiverId); 
        if (connectionId != null)
        {
            await Clients.User(receiverId).SendAsync("ReceivePrivateMessage", senderName, message);
        }
    }
    
    private string? GetConnectionId(string userId)
    {
        if (_userConnections.TryGetValue(userId, out var connectionId))
        {
            return connectionId;
        }
        return null;
    }

}
