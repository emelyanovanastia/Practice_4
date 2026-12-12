using ChatApp.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace ChatApp.Hubs
{
    public class ChatHub : Hub
    {
        [Authorize(Roles = "admin")]
        public async Task Remove(string guid)
        {
            await this.Clients.All.SendAsync("RemoveMessage", guid);
        }
        
        public async Task Send(string message)
        {

            var model = new MessageModel
            {
                Id = Guid.NewGuid(),
                Message = message,
                Date = DateTime.UtcNow.ToString("dd.MM.yyyy HH:mm:ss"),
                User = Context.User?.Identity?.Name
            };


            await this.Clients.All.SendAsync("SendMessage", model);
        }

    }
}
