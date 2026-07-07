using Microsoft.Extensions.Configuration;
using System.Net.Http;

namespace UdemyCarBook.WebUI.Services
{
    public class HttpClientService
    {
        public HttpClient Client { get; }

        public HttpClientService(HttpClient client, IConfiguration configuration)
        {
            Client = client;
            var baseUrl = configuration["ApiSettings:BaseUrl"] ?? "https://localhost:7216/api/";
            Client.BaseAddress = new Uri(baseUrl);
        }
    }
}
