using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace ChatApp.Services;
public class CustomUserIdProvider : IUserIdProvider
{
    public string? GetUserId(HubConnectionContext connection)
    {
        // اینجا از Claim مربوط به آیدی کاربر استفاده می‌کنیم
        return connection.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
    }
}
