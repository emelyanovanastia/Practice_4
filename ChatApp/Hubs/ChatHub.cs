using ChatApp.Data;
using ChatApp.Models;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace ChatApp.Hubs
{
    [Authorize]
    public class ChatHub : Hub
    {

        private readonly AppDbContext _db;

        public ChatHub(AppDbContext db)
        {
            _db = db;
        }


        [Authorize(Roles = "admin")]
        public async Task Remove(Guid guid)
        {

            var model = await _db.Messages.FindAsync(guid);

            if (model == null)
                return;

            _db.Messages.Remove(model);

            await _db.SaveChangesAsync();

            await Clients.All.SendAsync("RemoveMessage", guid);

        }
        
        public async Task Send(string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return;

            var model = new MessageModel
            {
                Id = Guid.NewGuid(),
                Message = message.Trim(),
                Date = DateTime.UtcNow.ToString("dd.MM.yyyy HH:mm:ss"),
                User = Context.User?.Identity?.Name
            };

            _db.Messages.Add(model);

            await _db.SaveChangesAsync();

            await Clients.All.SendAsync("SendMessage", model);
        }

    }
}
