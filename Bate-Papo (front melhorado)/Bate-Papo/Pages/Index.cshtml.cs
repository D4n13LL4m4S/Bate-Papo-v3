using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Net.Sockets;
using System.Net;

namespace Bate_Papo.Pages
{
    public class IndexModel : PageModel
    {
        public string ChatUrl { get; set; }

        public void OnGet()
        {
            string tunnelUrl = Environment.GetEnvironmentVariable("VS_TUNNEL_URL");

            if (!string.IsNullOrEmpty(tunnelUrl))
            {
                ChatUrl = $"{tunnelUrl.TrimEnd('/')}/Chat";
            }
            else
            {
                string localIp = GetLocalIpAddress();
                ChatUrl = $"http://{localIp}:5000/Chat";
            }
        }

        private string GetLocalIpAddress()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    return ip.ToString();
                }
            }
            return "localhost";
        }
    }
}