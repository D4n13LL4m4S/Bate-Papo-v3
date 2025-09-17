using Microsoft.AspNetCore.SignalR;

namespace Bate_Papo.Hubs
{
    public class ChatHub : Hub
    {
        private static readonly List<(string User, string Message, string Color, bool IsMedia, string MediaUrl, string Timestamp)> MessageHistory =
            new List<(string, string, string, bool, string, string)>();

        private string GetColorForUsername(string username)
        {
            int hash = 17;
            for (int i = 0; i < username.Length; i++)
            {
                hash = (hash * 23) ^ username[i] ^ (hash << 11) ^ (hash >> 5);
            }
            int hue = Math.Abs(hash % 360);
            int saturation = 60 + Math.Abs(hash % 31);
            int lightness = 40 + Math.Abs(hash % 21);
            return $"hsl({hue}, {saturation}%, {lightness}%)";
        }

        public override async Task OnConnectedAsync()
        {
            foreach (var (user, message, color, isMedia, mediaUrl, timestamp) in MessageHistory)
            {
                if (isMedia)
                {
                    await Clients.Caller.SendAsync("ReceiveMedia", user, mediaUrl, color, timestamp);
                }
                else
                {
                    await Clients.Caller.SendAsync("ReceiveMessage", user, message, color, timestamp);
                }
            }
            await base.OnConnectedAsync();
        }

        public async Task SendMessage(string user, string message)
        {
            string color = GetColorForUsername(user);
            string timestamp = DateTime.Now.ToString("HH:mm:ss"); // Formato HH:MM:SS
            MessageHistory.Add((user, message, color, false, null, timestamp));
            await Clients.All.SendAsync("ReceiveMessage", user, message, color, timestamp);
        }

        public async Task SendMedia(string user, string mediaUrl)
        {
            string color = GetColorForUsername(user);
            string timestamp = DateTime.Now.ToString("HH:mm:ss"); // Formato HH:MM:SS
            MessageHistory.Add((user, null, color, true, mediaUrl, timestamp));
            await Clients.All.SendAsync("ReceiveMedia", user, mediaUrl, color, timestamp);
        }

        public async Task NotifyTyping(string user)
        {
            string color = GetColorForUsername(user);
            await Clients.Others.SendAsync("ReceiveTyping", user, color);
        }

        public async Task NotifyStopTyping(string user)
        {
            await Clients.Others.SendAsync("ReceiveStopTyping", user);
        }
    }
}